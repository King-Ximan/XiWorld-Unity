// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - makes the Universal Render Pipeline asset (HDR on for bloom) and sets it for every
// quality level, once URP is in the project. Compiles only when the URP package is there.
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace XiWorld.Setup
{
    [InitializeOnLoad]
    public static class XiWorldUrpSetup
    {
        const string Folder = "Assets/Settings";
        const string PipelinePath = Folder + "/XiWorld URP.asset";
        const string RendererPath = Folder + "/XiWorld URP Renderer.asset";

        static XiWorldUrpSetup()
        {
            if (Application.isBatchMode && GraphicsSettings.defaultRenderPipeline != null) return;
            EditorApplication.delayCall += Ensure;
        }

        [MenuItem("Tools/XiWorld/Set up render pipeline")]
        public static void Ensure()
        {
            var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (asset == null)
            {
                Directory.CreateDirectory(Folder);
                var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                // Post-processing data so bloom works (the getter is editor-only and not always public).
                var getPost = typeof(PostProcessData).GetMethod("GetDefaultPostProcessData", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                if (getPost != null) rendererData.postProcessData = getPost.Invoke(null, null) as PostProcessData;
                AssetDatabase.CreateAsset(rendererData, RendererPath);

                asset = UniversalRenderPipelineAsset.Create(rendererData);
                asset.supportsHDR = true;
                asset.msaaSampleCount = 4;
                AssetDatabase.CreateAsset(asset, PipelinePath);
                AssetDatabase.SaveAssets();
                Debug.Log("XiWorld setup: made the URP asset at " + PipelinePath + ".");
            }

            if (GraphicsSettings.defaultRenderPipeline != asset) GraphicsSettings.defaultRenderPipeline = asset;
            int current = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; ++i)
            {
                QualitySettings.SetQualityLevel(i, false);
                if (QualitySettings.renderPipeline != null && QualitySettings.renderPipeline != asset) QualitySettings.renderPipeline = asset;
            }
            QualitySettings.SetQualityLevel(current, false);
            AssetDatabase.SaveAssets();
        }
    }
}
