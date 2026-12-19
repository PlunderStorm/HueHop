// HueHop - Copyright (C) 2026 Matteo Grimoldi
// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.Win32;

namespace HueHop
{
    public class MonitorInfo
    {
        public string Id;
        public string Name;
        public override string ToString() { return Name; }
    }

    /// <summary>Talks to monitors over DDC/CI with the documented Windows API (dxva2.dll).</summary>
    public class DdcMonitorApi : IMonitorApi
    {
        [StructLayout(LayoutKind.Sequential)]
        struct RECT { public int L, T, R, B; }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct MONITORINFOEX
        {
            public int cbSize; public RECT rc, work; public uint flags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string device;
        }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct DISPLAY_DEVICE
        {
            public int cb;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string name;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string text;
            public uint flags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string id;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string key;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Unicode)]
        struct PHYSICAL_MONITOR
        {
            public IntPtr handle;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string text;
        }
        delegate bool EnumProc(IntPtr monitor, IntPtr dc, IntPtr rect, IntPtr data);

        [DllImport("user32.dll")] static extern bool EnumDisplayMonitors(IntPtr dc, IntPtr clip, EnumProc proc, IntPtr data);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool GetMonitorInfoW(IntPtr monitor, ref MONITORINFOEX info);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool EnumDisplayDevicesW(string device, uint index, ref DISPLAY_DEVICE dd, uint flags);
        [DllImport("dxva2.dll")] static extern bool GetNumberOfPhysicalMonitorsFromHMONITOR(IntPtr monitor, out uint count);
        [DllImport("dxva2.dll")] static extern bool GetPhysicalMonitorsFromHMONITOR(IntPtr monitor, uint count, [Out] PHYSICAL_MONITOR[] list);
        [DllImport("dxva2.dll")] static extern bool DestroyPhysicalMonitor(IntPtr handle);
        [DllImport("dxva2.dll")] static extern bool GetVCPFeatureAndVCPFeatureReply(IntPtr handle, byte code, IntPtr type, out uint current, out uint max);
        [DllImport("dxva2.dll")] static extern bool SetVCPFeature(IntPtr handle, byte code, uint value);

        // The DDC/CI bus handles one request at a time.
        static readonly object bus = new object();

        static List<KeyValuePair<IntPtr, string>> Displays()
        {
            List<KeyValuePair<IntPtr, string>> list = new List<KeyValuePair<IntPtr, string>>();
            EnumProc proc = delegate(IntPtr m, IntPtr a, IntPtr b, IntPtr c)
            {
                MONITORINFOEX info = new MONITORINFOEX();
                info.cbSize = Marshal.SizeOf(typeof(MONITORINFOEX));
                if (GetMonitorInfoW(m, ref info)) list.Add(new KeyValuePair<IntPtr, string>(m, info.device));
                return true;
            };
            EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, proc, IntPtr.Zero);
            GC.KeepAlive(proc);
            return list;
        }

        // Stable per monitor and port, unlike \\.\DISPLAY1 which can be renumbered.
        static string InterfaceId(string device)
        {
            DISPLAY_DEVICE dd = new DISPLAY_DEVICE();
            dd.cb = Marshal.SizeOf(typeof(DISPLAY_DEVICE));
            return EnumDisplayDevicesW(device, 0, ref dd, 1) && !string.IsNullOrEmpty(dd.id) ? dd.id : device;
        }

        public List<MonitorInfo> List()
        {
            List<MonitorInfo> result = new List<MonitorInfo>();
            foreach (KeyValuePair<IntPtr, string> d in Displays())
            {
                string id = InterfaceId(d.Value);
                string name = EdidName(id);
                string display = d.Value.Replace(@"\\.\", "");
                result.Add(new MonitorInfo { Id = id, Name = (name ?? "Monitor") + "  (" + display + ")" });
            }
            return result;
        }

        static string EdidName(string interfaceId)
        {
            try
            {
                string[] p = interfaceId.Split(new[] { '#' });
                if (p.Length < 3) return null;
                using (RegistryKey k = Registry.LocalMachine.OpenSubKey(
                    @"SYSTEM\CurrentControlSet\Enum\DISPLAY\" + p[1] + "\\" + p[2] + @"\Device Parameters"))
                    return k == null ? null : ParseEdidName(k.GetValue("EDID") as byte[]);
            }
            catch (Exception) { return null; }
        }

        public static string ParseEdidName(byte[] edid)
        {
            if (edid == null || edid.Length < 128) return null;
            for (int o = 54; o <= 108; o += 18)
                if (edid[o] == 0 && edid[o + 1] == 0 && edid[o + 3] == 0xFC)
                {
                    string s = Encoding.ASCII.GetString(edid, o + 5, 13);
                    int end = s.IndexOf('\n');
                    s = (end >= 0 ? s.Substring(0, end) : s).Trim();
                    return s.Length == 0 ? null : s;
                }
            return null;
        }

        static bool With(string id, Func<IntPtr, bool> action)
        {
            lock (bus)
            {
                foreach (KeyValuePair<IntPtr, string> d in Displays())
                {
                    if (!string.Equals(InterfaceId(d.Value), id, StringComparison.OrdinalIgnoreCase)) continue;
                    uint n;
                    if (!GetNumberOfPhysicalMonitorsFromHMONITOR(d.Key, out n) || n == 0) return false;
                    PHYSICAL_MONITOR[] list = new PHYSICAL_MONITOR[n];
                    if (!GetPhysicalMonitorsFromHMONITOR(d.Key, n, list)) return false;
                    try
                    {
                        for (int attempt = 0; attempt < 3; attempt++)
                        {
                            if (action(list[0].handle)) return true;
                            Thread.Sleep(80);
                        }
                        return false;
                    }
                    finally { foreach (PHYSICAL_MONITOR m in list) DestroyPhysicalMonitor(m.handle); }
                }
                return false;
            }
        }

        public bool Read(string id, int code, out int value)
        {
            uint current = 0, max;
            bool ok = With(id, h => GetVCPFeatureAndVCPFeatureReply(h, (byte)code, IntPtr.Zero, out current, out max));
            value = (int)current;
            return ok;
        }

        public bool Write(string id, int code, int value)
        {
            // Only picture-mode codes: never input, power or factory-reset ones.
            if (!ModeCodes.Contains(code)) return false;
            return With(id, h => SetVCPFeature(h, (byte)code, (uint)value));
        }

        public static readonly int[] ModeCodes = { 0x15, 0xDC, 0x14 };
    }

    public static class Apps
    {
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr window, out uint pid);

        /// <summary>File name of the program in the foreground, e.g. "game.exe". Null while Windows is switching windows.</summary>
        public static string Foreground()
        {
            uint pid;
            IntPtr w = GetForegroundWindow();
            if (w == IntPtr.Zero) return null;
            GetWindowThreadProcessId(w, out pid);
            if (pid == 0) return null;
            try { using (Process p = Process.GetProcessById((int)pid)) return p.ProcessName + ".exe"; }
            catch (Exception) { return null; }
        }

        /// <summary>Programs that have a visible window, as exe name and window title.</summary>
        public static List<KeyValuePair<string, string>> Running()
        {
            Dictionary<string, string> found = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            int self = Process.GetCurrentProcess().Id;
            foreach (Process p in Process.GetProcesses())
                using (p)
                {
                    try
                    {
                        if (p.Id == self || p.MainWindowHandle == IntPtr.Zero || p.MainWindowTitle.Length == 0) continue;
                        found[p.ProcessName + ".exe"] = p.MainWindowTitle;
                    }
                    catch (Exception) { }
                }
            return found.OrderBy(x => x.Key, StringComparer.OrdinalIgnoreCase).ToList();
        }
    }

    /// <summary>"Start with Windows": the per-user Run key, also listed in Task Manager > Startup apps.</summary>
    public static class Startup
    {
        const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        static string Command { get { return "\"" + System.Windows.Forms.Application.ExecutablePath + "\" --tray"; } }

        public static bool Enabled
        {
            get
            {
                using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RunKey))
                    return k != null && k.GetValue("HueHop") != null;
            }
            set
            {
                using (RegistryKey k = Registry.CurrentUser.CreateSubKey(RunKey))
                    if (value) k.SetValue("HueHop", Command); else k.DeleteValue("HueHop", false);
            }
        }

        /// <summary>If the exe was moved, keep the entry pointing at it.</summary>
        public static void Refresh() { if (Enabled) Enabled = true; }
    }
}
