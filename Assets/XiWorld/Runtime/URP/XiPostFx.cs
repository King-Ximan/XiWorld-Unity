// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - bloom and tone mapping through URP so the glowing parts glow like the C++ version.
// Off on Low graphics (Quest by default), where every millisecond counts.
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace XiWorld
{
    public static class XiPostFx
    {
        static Volume s_volume;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Hook()
        {
            XiWorldBoot.CameraReady += OnCamera;
            XiWorldBoot.GraphicsChanged += low => { if (s_volume != null) s_volume.enabled = !low; };
        }

        static void OnCamera(Camera cam)
        {
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;

            var go = new GameObject("XiWorld post effects");
            s_volume = go.AddComponent<Volume>();
            s_volume.isGlobal = true;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1.0f);
            bloom.intensity.Override(0.9f);
            bloom.scatter.Override(0.6f);
            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);
            s_volume.sharedProfile = profile;
            s_volume.enabled = !XiWorldBoot.IsLowGraphics;
        }
    }
}
