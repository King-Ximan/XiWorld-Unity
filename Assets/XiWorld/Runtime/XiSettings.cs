// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - player settings in settings.txt. Voice control is opt-in and starts off, always
// (Xi's rule); graphics has Auto, High and Low.
using System;
using System.IO;
using UnityEngine;

namespace XiWorld
{
    public enum GraphicsLevel { Auto, High, Low }

    public static class XiSettings
    {
        public static bool Voice { get; set; } = false;
        public static GraphicsLevel Graphics { get; set; } = GraphicsLevel.Auto;
        public static float MouseSpeed { get; set; } = 1.0f;
        public static bool SnapTurn { get; set; } = true;   // VR comfort: snap turn on the right stick

        static string FilePath => Path.Combine(Application.persistentDataPath, "settings.txt");

        public static void Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return;
                foreach (var raw in File.ReadAllLines(FilePath))
                {
                    int eq = raw.IndexOf('=');
                    if (eq <= 0) continue;
                    var key = raw.Substring(0, eq).Trim().ToLowerInvariant();
                    var value = raw.Substring(eq + 1).Trim().ToLowerInvariant();
                    switch (key)
                    {
                        case "voice": Voice = value == "on"; break;
                        case "graphics": Graphics = value == "high" ? GraphicsLevel.High : value == "low" ? GraphicsLevel.Low : GraphicsLevel.Auto; break;
                        case "mouse": if (float.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var m)) MouseSpeed = Mathf.Clamp(m, 0.2f, 4f); break;
                        case "snapturn": SnapTurn = value != "off"; break;
                    }
                }
            }
            catch (Exception e) { Debug.LogWarning("XiWorld: could not read settings.txt: " + e.Message); }
        }

        public static void Save()
        {
            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                File.WriteAllText(FilePath,
                    "voice=" + (Voice ? "on" : "off") + "\n" +
                    "graphics=" + Graphics.ToString().ToLowerInvariant() + "\n" +
                    "mouse=" + MouseSpeed.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + "\n" +
                    "snapturn=" + (SnapTurn ? "on" : "off") + "\n");
            }
            catch (Exception e) { Debug.LogWarning("XiWorld: could not save settings.txt: " + e.Message); }
        }
    }
}
