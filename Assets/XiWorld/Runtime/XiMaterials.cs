// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - one shared material per colour and look, so the street batches well on Quest.
// The shaders live in Resources/Shaders, which keeps them in every build.
using System.Collections.Generic;
using UnityEngine;

namespace XiWorld
{
    public static class XiMaterials
    {
        static readonly Dictionary<string, Material> Cache = new Dictionary<string, Material>();
        static Shader s_solid, s_holo, s_floor, s_sky;

        public static Shader SolidShader => s_solid != null ? s_solid : (s_solid = Shader.Find("XiWorld/Solid"));
        public static Shader HoloShader => s_holo != null ? s_holo : (s_holo = Shader.Find("XiWorld/Hologram"));
        public static Shader FloorShader => s_floor != null ? s_floor : (s_floor = Shader.Find("XiWorld/Floor"));
        public static Shader SkyShader => s_sky != null ? s_sky : (s_sky = Shader.Find("XiWorld/Sky"));

        public static Material Solid(Color color, float emissive) => Get("s", SolidShader, color, emissive);
        public static Material Hologram(Color color, float emissive) => Get("h", HoloShader, color, emissive);

        static Material Get(string kind, Shader shader, Color color, float emissive)
        {
            string key = kind + ColorUtility.ToHtmlStringRGB(color) + emissive.ToString("0.00");
            if (Cache.TryGetValue(key, out var m) && m != null) return m;
            if (shader == null)
            {
                Debug.LogError("XiWorld: shader missing. Open Tools > XiWorld > Set up project once, then press Play again.");
                shader = Shader.Find("Hidden/InternalErrorShader");
            }
            m = new Material(shader) { name = "Xi " + key, enableInstancing = true };
            m.SetColor("_Color", color);
            m.SetFloat("_Emissive", emissive);
            Cache[key] = m;
            return m;
        }
    }
}
