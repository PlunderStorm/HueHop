// HueHop - Copyright (C) 2026 Matteo Grimoldi
// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace HueHop
{
    public class Profile
    {
        public string Name { get; set; }
        public int Value { get; set; }
        /// <summary>No notice near the clock when the monitor switches to this profile.</summary>
        public bool Quiet { get; set; }
    }

    public class GameRule
    {
        public string Exe { get; set; }
        public string Profile { get; set; }
    }

    public class Config
    {
        public string MonitorId { get; set; }
        /// <summary>VCP code holding the picture mode. 0x15 on LG monitors.</summary>
        public int ModeCode { get; set; }
        public string DesktopProfile { get; set; }
        /// <summary>Outside the listed programs, leave the monitor as the user set it by hand.</summary>
        public bool KeepDesktop { get; set; }
        /// <summary>Interface language: "it", "en", or empty to follow Windows.</summary>
        public string Language { get; set; }
        public List<Profile> Profiles { get; set; }
        public List<GameRule> Games { get; set; }

        public Config()
        {
            ModeCode = 0x15;
            Profiles = new List<Profile>();
            Games = new List<GameRule>();
        }

        public Profile Find(string name)
        {
            return Profiles.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        public GameRule FindGame(string exe)
        {
            return Games.FirstOrDefault(g => string.Equals(g.Exe, exe, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Profile wanted while <paramref name="exe"/> is in the foreground, or null to leave the monitor alone.</summary>
        public Profile Resolve(string exe)
        {
            return GameProfile(exe) ?? (KeepDesktop ? null : Find(DesktopProfile));
        }

        public Profile GameProfile(string exe)
        {
            GameRule g = FindGame(exe);
            return g == null ? null : Find(g.Profile);
        }

        public void RenameProfile(string oldName, string newName)
        {
            Profile p = Find(oldName);
            if (p == null) return;
            foreach (GameRule g in Games)
                if (string.Equals(g.Profile, oldName, StringComparison.OrdinalIgnoreCase)) g.Profile = newName;
            if (string.Equals(DesktopProfile, oldName, StringComparison.OrdinalIgnoreCase)) DesktopProfile = newName;
            p.Name = newName;
        }

        public void RemoveProfile(string name)
        {
            Profiles.RemoveAll(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
            Games.RemoveAll(g => string.Equals(g.Profile, name, StringComparison.OrdinalIgnoreCase));
            if (string.Equals(DesktopProfile, name, StringComparison.OrdinalIgnoreCase))
                DesktopProfile = Profiles.Count > 0 ? Profiles[0].Name : null;
        }

        public string ToJson() { return new JavaScriptSerializer().Serialize(this); }

        public static Config FromJson(string json)
        {
            Config c = new JavaScriptSerializer().Deserialize<Config>(json) ?? new Config();
            if (c.Profiles == null) c.Profiles = new List<Profile>();
            if (c.Games == null) c.Games = new List<GameRule>();
            return c;
        }

        /// <summary>Takes profiles, programs and mode code from an exported file. The monitor is kept unless the file's one is in <paramref name="connected"/>.</summary>
        public void ImportFrom(Config other, IEnumerable<string> connected)
        {
            if (other.MonitorId != null && connected.Any(id => string.Equals(id, other.MonitorId, StringComparison.OrdinalIgnoreCase))) MonitorId = other.MonitorId;
            ModeCode = other.ModeCode;
            Profiles = other.Profiles.Where(p => p != null && !string.IsNullOrEmpty(p.Name)).ToList();
            Games = other.Games.Where(g => g != null && !string.IsNullOrEmpty(g.Exe) && Find(g.Profile) != null).ToList();
            DesktopProfile = Find(other.DesktopProfile) != null ? other.DesktopProfile : (Profiles.Count > 0 ? Profiles[0].Name : null);
            KeepDesktop = other.KeepDesktop;
        }

        /// <summary>Reads an exported file. Null if it holds no profiles.</summary>
        public static Config ReadExport(string path)
        {
            try
            {
                Config c = FromJson(File.ReadAllText(path, Encoding.UTF8));
                return c.Profiles.Any(p => p != null && !string.IsNullOrEmpty(p.Name)) ? c : null;
            }
            catch (Exception) { return null; }
        }

        /// <summary>Copy kept in Documents, so profiles survive a Windows reinstall even without an export.</summary>
        public static string BackupPath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "HueHop", "HueHop backup.json"); }
        }

        /// <summary>Writes the profiles to a file that <see cref="ReadExport"/> can read. The language stays a choice of each PC.</summary>
        public void Export(string path)
        {
            Config c = Clone(); c.Language = null; c.Save(path);
        }

        public Config Clone() { return FromJson(ToJson()); }

        public static string DefaultPath
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HueHop", "config.json");
            }
        }

        public static Config Load(string path)
        {
            if (!File.Exists(path)) return new Config();
            try { return FromJson(File.ReadAllText(path, Encoding.UTF8)); }
            catch (Exception)
            {
                // Keep the unreadable file so nothing is lost, then start clean.
                File.Copy(path, path + ".bad", true);
                return new Config();
            }
        }

        public void Save(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, ToJson(), new UTF8Encoding(false));
            if (File.Exists(path)) File.Delete(path);
            File.Move(tmp, path);
        }
    }
}
