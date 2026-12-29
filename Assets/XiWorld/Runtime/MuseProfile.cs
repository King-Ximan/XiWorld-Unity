// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - the player's Muse profile: their Muse name and avatar, nothing else about the person
// (no real name, account or contact). Same two-line profile.txt as the C++ XiWorld:
//     name=Destiny
//     avatar=jaguar
// Avatars: "xiro" (stock), "jaguar", or "custom:<file>" for a picture in the Avatars folder.
// Until a Muse name is set, the player is XiRo (the fallback Xi asked for).
using System;
using System.IO;
using UnityEngine;

namespace XiWorld
{
    public static class MuseProfile
    {
        public static string Name { get; private set; } = "";
        public static string Avatar { get; private set; } = "";
        public static bool IsSet => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Avatar);
        public static string DisplayName => IsSet ? Name : "XiRo";

        static string FilePath => Path.Combine(Application.persistentDataPath, "profile.txt");
        public static string AvatarsFolder => Path.Combine(Application.persistentDataPath, "Avatars");

        public static void Load()
        {
            Name = ""; Avatar = "";
            try
            {
                if (!File.Exists(FilePath)) return;
                foreach (var raw in File.ReadAllLines(FilePath))
                {
                    var line = raw.Trim();
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    var key = line.Substring(0, eq).Trim().ToLowerInvariant();
                    var value = line.Substring(eq + 1).Trim();
                    if (key == "name") Name = Clean(value);
                    else if (key == "avatar") Avatar = value;
                }
            }
            catch (Exception e) { Debug.LogWarning("XiWorld: could not read profile.txt: " + e.Message); }
        }

        public static void Save(string name, string avatar)
        {
            Name = Clean(name);
            Avatar = string.IsNullOrWhiteSpace(avatar) ? "xiro" : avatar.Trim();
            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                File.WriteAllText(FilePath, "name=" + Name + "\navatar=" + Avatar + "\n");
            }
            catch (Exception e) { Debug.LogWarning("XiWorld: could not save profile.txt: " + e.Message); }
        }

        // A Muse name is a short display name: letters, digits, spaces, dot, dash and underscore, up to 24.
        public static string Clean(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new System.Text.StringBuilder();
            foreach (char ch in s.Trim())
            {
                if (char.IsLetterOrDigit(ch) || ch == ' ' || ch == '.' || ch == '-' || ch == '_') sb.Append(ch);
                if (sb.Length >= 24) break;
            }
            return sb.ToString().Trim();
        }
    }
}
