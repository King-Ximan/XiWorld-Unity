// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - start-up. Builds the whole landing world from code when the XiWorld scene loads, so the
// scene file stays empty and nothing has to be placed by hand: sky, floor grid, the street, the player
// and the clean HUD. Runs the same on Windows PC, PC VR over Link and Meta Quest.
using System;
using UnityEngine;

namespace XiWorld
{
    public class XiWorldBoot : MonoBehaviour
    {
        public const string Version = "0.1.0 (Unity)";

        /// Raised once the player camera exists (the URP add-on turns on bloom for PC here).
        public static event Action<Camera> CameraReady;
        public static XiPlayer Player { get; private set; }

        static readonly Vector3 SunDir = new Vector3(0.25f, 0.12f, 1f).normalized;   // low golden sun behind the store
        const float FogDensity = 0.012f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoStart()
        {
            if (FindFirstObjectByType<XiWorldBoot>() != null) return;
            new GameObject("XiWorld").AddComponent<XiWorldBoot>();
        }

        void Awake()
        {
            Application.targetFrameRate = XiInput.XrActive ? -1 : 120;
            XiSettings.Load();
            MuseProfile.Load();

            // A camera from an empty scene template would fight ours.
            foreach (var cam in FindObjectsByType<Camera>(FindObjectsSortMode.None)) Destroy(cam.gameObject);

            Shader.SetGlobalVector("_XiSunDir", new Vector4(SunDir.x, SunDir.y, SunDir.z, 0f));
            Shader.SetGlobalVector("_XiFog", new Vector4(FogDensity, 0f, 0f, 0f));
            if (XiMaterials.SkyShader != null) RenderSettings.skybox = new Material(XiMaterials.SkyShader) { name = "Xi Sky" };
            RenderSettings.fog = false;   // our shaders fog to the sky colour themselves
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.10f, 0.12f, 0.20f);

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.78f, 0.58f);
            sun.intensity = 1.2f;
            sun.shadows = LightShadows.None;
            sun.transform.SetParent(transform, false);
            sun.transform.rotation = Quaternion.LookRotation(-SunDir);

            LandingWorld.Build(transform);

            Player = XiPlayer.Create(transform, new Vector3(0f, 0.1f, -6f), 0f);
            var hud = gameObject.AddComponent<XiHud>();
            hud.player = Player;

            ApplyGraphics();
            CameraReady?.Invoke(Player.Eye);
            Debug.Log("XiWorld " + Version + " started as " + MuseProfile.DisplayName + ".");
        }

        /// Graphics Auto picks Low on Quest (Android) and High on PC.
        public static void ApplyGraphics()
        {
            bool low = XiSettings.Graphics == GraphicsLevel.Low ||
                       (XiSettings.Graphics == GraphicsLevel.Auto && Application.platform == RuntimePlatform.Android);
            QualitySettings.antiAliasing = low ? 2 : 4;
            if (Player != null && Player.Eye != null) Player.Eye.farClipPlane = low ? 160f : 400f;
            IsLowGraphics = low;
            GraphicsChanged?.Invoke(low);
        }

        public static bool IsLowGraphics { get; private set; }
        public static event Action<bool> GraphicsChanged;
    }
}
