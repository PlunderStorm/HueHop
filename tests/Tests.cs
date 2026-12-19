// HueHop - Copyright (C) 2026 Matteo Grimoldi
// SPDX-License-Identifier: GPL-3.0-or-later
// Plain console tests with a simulated monitor: no hardware or test framework needed.
using System;
using System.Collections.Generic;
using System.IO;
using HueHop;

class FakeMonitor : IMonitorApi
{
    public int Value = 15; public bool Broken; public List<int> Writes = new List<int>();
    public bool Read(string id, int code, out int v) { v = Value; return !Broken; }
    public bool Write(string id, int code, int v) { Writes.Add(v); if (Broken) return false; Value = v; return true; }
}

static class Tests
{
    static int failed;
    static void Check(string name, bool ok) { Console.WriteLine((ok ? "ok    " : "FAIL  ") + name); if (!ok) failed++; }

    static Config Sample()
    {
        Config c = new Config { MonitorId = "lg", DesktopProfile = "sRGB" };
        c.Profiles.Add(new Profile { Name = "sRGB", Value = 15 }); c.Profiles.Add(new Profile { Name = "Gamer 1", Value = 45 });
        c.Games.Add(new GameRule { Exe = "Aion2.exe", Profile = "Gamer 1" });
        return c;
    }

    static int Main()
    {
        FakeMonitor m = new FakeMonitor(); string fg = "explorer.exe"; DateTime now = new DateTime(2026, 1, 1);
        Engine e = new Engine(m, () => fg, () => now);
        Action<int> ticks = n => { for (int i = 0; i < n; i++) e.Tick(); };

        ticks(3); Check("no profiles: never writes", m.Writes.Count == 0 && e.State == EngineState.NotConfigured);
        e.SetConfig(Sample());
        ticks(3); Check("desktop mode on start", m.Value == 15 && m.Writes.Count == 1);
        fg = "AION2.exe"; ticks(1); Check("waits for a second reading", m.Value == 15);
        ticks(1); Check("game mode, exe case ignored", m.Value == 45 && e.CurrentProfile == "Gamer 1");
        ticks(20); Check("writes once, not every tick", m.Writes.Count == 2);
        fg = null; ticks(3); Check("no foreground: unchanged", m.Value == 45);
        fg = "chrome.exe"; ticks(2); Check("alt-tab goes back to desktop", m.Value == 15);
        fg = "aion2.exe"; ticks(1); fg = "chrome.exe"; ticks(3); Check("brief focus doesn't flicker", m.Writes.Count == 3);
        fg = "aion2.exe"; ticks(2); m.Value = 99; e.Invalidate(); ticks(2); Check("reapplied after resume", m.Value == 45);
        e.SetPaused(true); Check("pause restores desktop", m.Value == 15); ticks(5); Check("paused: nothing", m.Value == 15);
        e.SetPaused(false); ticks(2); Check("resume", m.Value == 45);
        e.RestoreDesktop(); Check("exit restores desktop", m.Value == 15);

        e.SetConfig(Sample()); m.Broken = true; m.Writes.Clear(); ticks(50);
        Check("failure backs off", m.Writes.Count == 1 && e.State == EngineState.MonitorError);
        m.Broken = false; now = now.AddMinutes(1); ticks(1); Check("recovers after failure", m.Value == 45 && e.State == EngineState.Active);

        m = new FakeMonitor { Value = 30 }; fg = "explorer.exe"; e = new Engine(m, () => fg, () => now);
        Config k = Sample(); k.KeepDesktop = true; e.SetConfig(k);
        ticks(5); Check("keep: desktop untouched on start", m.Value == 30 && m.Writes.Count == 0 && e.State == EngineState.Active);
        m.Value = 44; fg = "quake.exe"; ticks(5); e.Invalidate(); ticks(5); e.SetPaused(true); e.SetPaused(false); ticks(5);
        Check("keep: hand-picked mode stays in unlisted programs", m.Value == 44 && m.Writes.Count == 0);
        fg = "aion2.exe"; ticks(2); Check("keep: game mode applied", m.Value == 45);
        e.Invalidate(); ticks(3); e.SetConfig(k); ticks(3); fg = "explorer.exe"; ticks(2); Check("keep: gives back the mode it found", m.Value == 44);
        int n0 = m.Writes.Count; m.Value = 15; ticks(5); Check("keep: free to change again", m.Value == 15 && m.Writes.Count == n0);
        fg = "aion2.exe"; ticks(2); e.RestoreDesktop(); Check("keep: exit gives back the mode", m.Value == 15);
        fg = "explorer.exe"; ticks(3); e.Hold = true; fg = "aion2.exe"; ticks(5); Check("hold: no writes during a test", m.Value == 15);
        e.Hold = false; ticks(2); Check("hold released", m.Value == 45);
        Check("old config still loads", !Config.FromJson("{\"ModeCode\":21}").KeepDesktop);

        m = new FakeMonitor(); fg = "explorer.exe"; e = new Engine(m, () => fg, () => now);
        List<string> said = new List<string>(); e.Switched += said.Add; e.SetConfig(Sample());
        ticks(3); Check("notice: none for the mode set at start", said.Count == 0);
        fg = "aion2.exe"; ticks(2); fg = "explorer.exe"; ticks(2); Check("notice: game and back", string.Join(",", said) == "Gamer 1,sRGB");
        e.Invalidate(); ticks(3); Check("notice: not repeated when reapplied", said.Count == 2);
        Config q = Sample(); q.Find("Gamer 1").Quiet = true; e.SetConfig(q);
        fg = "aion2.exe"; ticks(2); Check("notice: quiet profile stays silent", said.Count == 2 && m.Value == 45);
        Check("quiet flag survives save", Config.FromJson(q.ToJson()).Find("Gamer 1").Quiet && !Config.FromJson("{\"Profiles\":[{\"Name\":\"A\"}]}").Profiles[0].Quiet);

        Config c = Sample(); c.RenameProfile("Gamer 1", "FPS"); Check("rename follows games", c.Resolve("aion2.exe").Name == "FPS");
        c.RenameProfile("sRGB", "Work"); Check("rename follows desktop", c.DesktopProfile == "Work");
        c.RemoveProfile("FPS"); Check("remove drops its games", c.Games.Count == 0 && c.Profiles.Count == 1);
        string dir = Path.Combine(Path.GetTempPath(), "huehop-" + Guid.NewGuid()), f = Path.Combine(dir, "config.json");
        c = Sample(); c.Profiles[1].Name = "Modalità \"X\""; c.Save(f); c.Save(f);
        Check("config round trip", Config.Load(f).Profiles[1].Name == "Modalità \"X\"" && Config.Load(f).ModeCode == 0x15);
        File.WriteAllText(f, "{broken"); Check("broken config is kept aside", Config.Load(f).Profiles.Count == 0 && File.Exists(f + ".bad"));
        Config ex = Sample(); ex.KeepDesktop = true; ex.Save(f);
        Config fresh = new Config { MonitorId = "new-id" }; fresh.ImportFrom(Config.ReadExport(f), new[] { "new-id" });
        Check("import brings profiles and programs", fresh.Profiles.Count == 2 && fresh.Resolve("aion2.exe").Value == 45 && fresh.KeepDesktop);
        Check("import keeps a monitor that is connected", fresh.MonitorId == "new-id");
        fresh.ImportFrom(Config.ReadExport(f), new[] { "LG" }); Check("import takes the file's monitor if present", fresh.MonitorId == "lg");
        File.WriteAllText(f, "{\"ModeCode\":21}"); Check("file without profiles refused", Config.ReadExport(f) == null);
        File.WriteAllText(f, "not json"); Check("broken export refused", Config.ReadExport(f) == null);
        File.WriteAllText(f, "{\"Profiles\":[{\"Name\":\"A\",\"Value\":1}],\"Games\":[{\"Exe\":\"x.exe\",\"Profile\":\"Missing\"}],\"DesktopProfile\":\"Gone\"}");
        fresh.ImportFrom(Config.ReadExport(f), new string[0]); Check("import drops dangling programs and fixes desktop", fresh.Games.Count == 0 && fresh.DesktopProfile == "A");
        Directory.Delete(dir, true);

        byte[] edid = new byte[128]; edid[72 + 3] = 0xFC; System.Text.Encoding.ASCII.GetBytes("LG ULTRAGEAR\n").CopyTo(edid, 72 + 5);
        Check("monitor name from EDID", DdcMonitorApi.ParseEdidName(edid) == "LG ULTRAGEAR" && DdcMonitorApi.ParseEdidName(null) == null);
        Check("unsafe codes refused", !new DdcMonitorApi().Write("x", 0x04, 1) && !new DdcMonitorApi().Write("x", 0xD6, 4));
        Console.WriteLine(failed == 0 ? "All passed" : failed + " failed");
        return failed;
    }
}
