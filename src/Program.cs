// HueHop - Copyright (C) 2026 Matteo Grimoldi
// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.Drawing;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("HueHop")]
[assembly: AssemblyProduct("HueHop")]
[assembly: AssemblyCopyright("Copyright (C) 2026 Matteo Grimoldi. GPL-3.0-or-later")]
[assembly: AssemblyDescription("Switches the monitor picture mode per program")]
[assembly: AssemblyVersion("1.4.0.0")]
[assembly: AssemblyFileVersion("1.4.0.0")]
[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]

namespace HueHop
{
    static class Program
    {
        /// <summary>Set before quitting to start a fresh copy, e.g. after a language change.</summary>
        public static bool RestartRequested;

        static void Report(Exception ex)
        {
            MessageBox.Show(ex.ToString(), "HueHop", MessageBoxButtons.OK, MessageBoxIcon.Error);   // Ctrl+C copies the text
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main(string[] args)
        {
            bool first;
            using (Mutex mutex = new Mutex(true, @"Local\HueHop.Instance", out first))
            using (EventWaitHandle show = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\HueHop.Show"))
            {
                if (!first) { show.Set(); return; }   // already running: bring that window up
                SetProcessDPIAware();
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                Application.ThreadException += delegate(object o, ThreadExceptionEventArgs e) { Report(e.Exception); };
                try { Application.Run(new TrayApp(Array.IndexOf(args, "--tray") >= 0, show)); }
                catch (Exception ex) { Report(ex); }
                if (RestartRequested) mutex.ReleaseMutex();
            }
            if (RestartRequested)
                try { System.Diagnostics.Process.Start(Application.ExecutablePath); } catch (Exception ex) { Report(ex); }
        }
    }

    class TrayApp : ApplicationContext
    {
        readonly NotifyIcon tray = new NotifyIcon();
        readonly MainForm form;
        readonly Engine engine;
        readonly Thread worker;
        readonly ManualResetEvent stop = new ManualResetEvent(false);
        readonly RegisteredWaitHandle wait;
        bool hinted;

        public TrayApp(bool hidden, EventWaitHandle show)
        {
            string path = Config.DefaultPath;
            Config cfg = Config.Load(path);
            T.Use(cfg.Language);
            DdcMonitorApi api = new DdcMonitorApi();
            engine = new Engine(api, Apps.Foreground, () => DateTime.UtcNow);
            form = new MainForm(cfg, path, api, engine, api.List);
            engine.SetConfig(cfg);
            try { Startup.Refresh(); } catch (Exception) { }

            ContextMenuStrip menu = Menus.Create(SystemFonts.MessageBoxFont);
            menu.Items.Add(T.Open, null, delegate { ShowForm(); });
            ToolStripItem pause = menu.Items.Add(T.Pause, null, delegate { form.TogglePause(); });
            menu.Items.Add(T.Exit, null, delegate { Quit(); });
            menu.Opening += delegate { pause.Text = engine.Paused ? T.Resume : T.Pause; };
            tray.Icon = Ui.AppIcon(); tray.Text = "HueHop"; tray.ContextMenuStrip = menu; tray.Visible = true;
            tray.DoubleClick += delegate { ShowForm(); };
            form.StatusChanged += delegate { string s = "HueHop: " + form.StatusText; tray.Text = s.Length > 63 ? s.Substring(0, 63) : s; };
            engine.Switched += name => { try { form.BeginInvoke(new Action(() => tray.ShowBalloonTip(2000, "HueHop", T.SwitchedTo(name), ToolTipIcon.None))); } catch (Exception) { } };
            form.PausedByHotkey += paused => tray.ShowBalloonTip(2000, "HueHop", paused ? T.PausedNotice : T.ResumedNotice, ToolTipIcon.None);
            form.LanguageChanged += delegate { Program.RestartRequested = true; Quit(); };
            form.HiddenToTray += delegate { if (!hinted) { hinted = true; tray.ShowBalloonTip(3000, "HueHop", T.TrayHint, ToolTipIcon.Info); } };

            IntPtr handle = form.Handle;   // create the handle now so BeginInvoke works while hidden
            wait = ThreadPool.RegisterWaitForSingleObject(show, delegate { try { form.BeginInvoke(new Action(ShowForm)); } catch (Exception) { } }, null, -1, false);
            SystemEvents.PowerModeChanged += OnPower;
            SystemEvents.DisplaySettingsChanged += OnDisplay;
            SystemEvents.SessionEnding += OnSessionEnding;
            worker = new Thread(Loop) { IsBackground = true, Name = "engine" };
            worker.Start();
            if (!hidden || cfg.Profiles.Count == 0) ShowForm();
        }

        void Loop()
        {
            while (!stop.WaitOne(400))
                try { engine.Tick(); } catch (Exception) { }
        }

        void OnPower(object s, PowerModeChangedEventArgs e) { if (e.Mode == PowerModes.Resume) engine.Invalidate(); }
        void OnDisplay(object s, EventArgs e) { engine.Invalidate(); }
        void OnSessionEnding(object s, SessionEndingEventArgs e) { Finish(); }

        void ShowForm()
        {
            form.Show();
            if (form.WindowState == FormWindowState.Minimized) form.WindowState = FormWindowState.Normal;
            form.Activate();
        }

        void Finish() { stop.Set(); worker.Join(2000); try { engine.RestoreDesktop(); } catch (Exception) { } }

        void Quit()
        {
            SystemEvents.PowerModeChanged -= OnPower;
            SystemEvents.DisplaySettingsChanged -= OnDisplay;
            SystemEvents.SessionEnding -= OnSessionEnding;
            wait.Unregister(null);
            tray.Visible = false;
            Finish();
            form.ReallyClose = true; form.Close();
            ExitThread();
        }
    }
}
