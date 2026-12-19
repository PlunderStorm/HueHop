// HueHop - Copyright (C) 2026 Matteo Grimoldi
// SPDX-License-Identifier: GPL-3.0-or-later
using System;

namespace HueHop
{
    public interface IMonitorApi
    {
        bool Read(string monitorId, int code, out int value);
        bool Write(string monitorId, int code, int value);
    }

    public enum EngineState { NotConfigured, Paused, Active, MonitorError }

    /// <summary>Decides which picture mode should be active. Has no Windows dependency, so it can be tested anywhere.</summary>
    public class Engine
    {
        readonly IMonitorApi api;
        readonly Func<string> foreground;
        readonly Func<DateTime> clock;
        readonly object gate = new object();
        Config cfg;
        string applied, pending;
        int? before;   // mode found when entering a program, given back when leaving it (KeepDesktop only)
        bool hold;
        int fails;
        DateTime retryAt = DateTime.MinValue;
        string announced;   // last profile the user was told about
        bool started;

        /// <summary>The monitor switched to another profile (not raised for the first mode set at start). Raised on the engine's thread.</summary>
        public event Action<string> Switched;

        public bool Paused { get; private set; }
        public EngineState State { get; private set; }
        public string CurrentExe { get; private set; }
        public string CurrentProfile { get; private set; }

        public Engine(IMonitorApi api, Func<string> foreground, Func<DateTime> clock)
        {
            this.api = api; this.foreground = foreground; this.clock = clock; cfg = new Config();
        }

        public void SetConfig(Config c)
        {
            lock (gate)
            {
                if (!c.KeepDesktop || c.MonitorId != cfg.MonitorId || c.ModeCode != cfg.ModeCode) before = null;
                cfg = c.Clone(); Reset();
            }
        }

        /// <summary>Forget what was applied, so the right mode is sent again (after sleep, display changes, a test).</summary>
        public void Invalidate() { lock (gate) Reset(); }

        /// <summary>While true the engine doesn't touch the monitor (used while testing a profile).</summary>
        public bool Hold { get { return hold; } set { lock (gate) { hold = value; Reset(); } } }

        void Reset() { applied = null; pending = null; fails = 0; retryAt = DateTime.MinValue; }

        static string Key(Config c, int value) { return c.MonitorId + "|" + c.ModeCode + "|" + value; }

        public void Tick()
        {
            lock (gate)
            {
                if (hold) return;
                if (Paused) { State = EngineState.Paused; return; }
                if (cfg.Profiles.Count == 0 || (!cfg.KeepDesktop && cfg.Find(cfg.DesktopProfile) == null)) { State = EngineState.NotConfigured; return; }
                string exe = foreground();
                if (string.IsNullOrEmpty(exe)) return;
                CurrentExe = exe;

                Profile game = cfg.GameProfile(exe);
                bool leaving = game == null && cfg.KeepDesktop;
                if (leaving && before == null)
                {
                    // "Don't change": nothing of ours to undo, so the mode picked by hand stays.
                    Reset(); CurrentProfile = null; State = EngineState.Active; return;
                }
                int value = leaving ? before.Value : (game ?? cfg.Find(cfg.DesktopProfile)).Value;
                string key = Key(cfg, value);
                if (key == applied && !leaving) { pending = null; CurrentProfile = cfg.Resolve(exe).Name; State = EngineState.Active; return; }
                // Ask for two identical readings, so passing over a window in alt-tab doesn't make the panel flicker.
                if (key != pending) { pending = key; fails = 0; retryAt = DateTime.MinValue; return; }
                if (clock() < retryAt) return;
                int current;
                if (cfg.KeepDesktop && !leaving && before == null && api.Read(cfg.MonitorId, cfg.ModeCode, out current)) before = current;
                if (api.Write(cfg.MonitorId, cfg.ModeCode, value))
                {
                    Reset(); State = EngineState.Active;
                    if (leaving) { before = null; CurrentProfile = null; announced = null; }
                    else
                    {
                        applied = key; Profile p = cfg.Resolve(exe); CurrentProfile = p.Name;
                        if (started && p.Name != announced && !p.Quiet && Switched != null) Switched(p.Name);
                        announced = p.Name;
                    }
                    started = true;
                }
                else
                {
                    fails = Math.Min(fails + 1, 5);
                    retryAt = clock().AddSeconds(1 << fails);
                    State = EngineState.MonitorError;
                }
            }
        }

        public void SetPaused(bool paused)
        {
            lock (gate)
            {
                Paused = paused; started = false;
                if (paused) { RestoreDesktop(); State = EngineState.Paused; }
                Reset();
            }
        }

        public void RestoreDesktop()
        {
            lock (gate)
            {
                if (cfg.KeepDesktop)
                {
                    if (before != null) api.Write(cfg.MonitorId, cfg.ModeCode, before.Value);
                    before = null; return;
                }
                Profile d = cfg.Find(cfg.DesktopProfile);
                if (d != null && applied != null && applied != Key(cfg, d.Value)) api.Write(cfg.MonitorId, cfg.ModeCode, d.Value);
            }
        }
    }
}
