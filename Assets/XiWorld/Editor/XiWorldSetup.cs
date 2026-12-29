// © 2026 King Ximan. All rights reserved.
// XiWorld (Unity) - one-time project setup, so the project can be opened straight from GitHub:
//   1. adds the packages: Universal Render Pipeline, Input System, XR Plug-in Management, OpenXR
//   2. sets input to "Both", Linear colour, the XiWorld name, and Quest-ready Android settings
//   3. makes the XiWorld scene and puts it first in the build list
//   4. turns on OpenXR for PC and for Android (Meta Quest), with the Meta Quest and Touch controller features
// It runs once by itself after the first open and can be run again from Tools > XiWorld > Set up project.
// The XR step uses reflection, so a change in those packages can never stop the project from compiling;
// if it can't finish, the Console says which two boxes to tick by hand.
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.PackageManager;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace XiWorld.Setup
{
    [InitializeOnLoad]
    public static class XiWorldSetup
    {
        const string DoneFile = "ProjectSettings/XiWorldSetup.txt";
        public const string ScenePath = "Assets/Scenes/XiWorld.unity";
        static readonly string[] Packages =
        {
            "com.unity.render-pipelines.universal",
            "com.unity.inputsystem",
            "com.unity.xr.management",
            "com.unity.xr.openxr",
        };

        static XiWorldSetup()
        {
            if (Application.isBatchMode) return;
            EditorApplication.delayCall += () =>
            {
                if (!File.Exists(DoneFile) || NeedsPackages()) Run();
                else TryXr(quiet: true);
            };
        }

        [MenuItem("Tools/XiWorld/Set up project")]
        public static void Run()
        {
            SetProjectSettings();
            MakeScene();
            if (NeedsPackages())
            {
                Debug.Log("XiWorld setup: adding " + string.Join(", ", Packages) + ". Unity reloads when they're in, then setup finishes by itself.");
                Client.AddAndRemove(Packages, null);
                return;   // the domain reloads after the packages land; the static constructor runs again
            }
            TryXr(quiet: false);
            File.WriteAllText(DoneFile, "XiWorld setup done " + DateTime.UtcNow.ToString("u") + "\n");
            Debug.Log("XiWorld setup: done. Open Assets/Scenes/XiWorld.unity and press Play.");
        }

        static bool NeedsPackages()
        {
            string manifest = File.Exists("Packages/manifest.json") ? File.ReadAllText("Packages/manifest.json") : "";
            return Packages.Any(p => !manifest.Contains("\"" + p + "\""));
        }

        static void SetProjectSettings()
        {
            PlayerSettings.companyName = "Nikola Solutions LLC";
            PlayerSettings.productName = "XiWorld";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.bundleVersion = XiWorld.XiWorldBoot.Version.Split(' ')[0];

            // Input: both the old Input Manager and the Input System, so nothing breaks either way.
            var ps = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").FirstOrDefault();
            if (ps != null)
            {
                var so = new SerializedObject(ps);
                var p = so.FindProperty("activeInputHandler");
                if (p != null && p.intValue != 2) { p.intValue = 2; so.ApplyModifiedPropertiesWithoutUndo(); }
            }

            // Meta Quest: 64-bit ARM, IL2CPP, Vulkan, Android 12L (API 32) or newer.
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.nikolasolutions.xiworld");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)32;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { UnityEngine.Rendering.GraphicsDeviceType.Vulkan });

            // Windows PC: Mono, so the PC build needs no extra Unity module.
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            AssetDatabase.SaveAssets();
        }

        static void MakeScene()
        {
            if (!File.Exists(ScenePath))
            {
                Directory.CreateDirectory("Assets/Scenes");
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                // The world is built from code at start (XiWorldBoot); this object just marks the scene.
                new GameObject("XiWorld (built at start)");
                EditorSceneManager.SaveScene(scene, ScenePath);
            }
            var scenes = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // --- OpenXR for PC VR and Meta Quest, through reflection (see the note at the top).
        static void TryXr(bool quiet)
        {
            try
            {
                bool pc = EnableOpenXr(BuildTargetGroup.Standalone);
                bool quest = EnableOpenXr(BuildTargetGroup.Android);
                bool features = EnableQuestFeatures();
                if (!quiet || !(pc && quest && features))
                    Debug.Log($"XiWorld setup: OpenXR on PC {(pc ? "on" : "not set")}, on Quest {(quest ? "on" : "not set")}, Meta Quest features {(features ? "on" : "not set")}.");
                if (!(pc && quest && features) && !quiet) ManualXrHint();
            }
            catch (Exception e)
            {
                if (!quiet) { Debug.LogWarning("XiWorld setup: couldn't turn on OpenXR by itself (" + e.Message + ")."); ManualXrHint(); }
            }
        }

        static void ManualXrHint()
        {
            Debug.LogWarning("XiWorld setup: in Edit > Project Settings > XR Plug-in Management, tick OpenXR on the PC tab and on the Android tab, " +
                             "then on the Android tab under OpenXR tick the Meta Quest feature group and add the Oculus Touch Controller Profile.");
        }

        static Type FindType(string fullName) =>
            AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(fullName, false)).FirstOrDefault(t => t != null);

        static bool EnableOpenXr(BuildTargetGroup group)
        {
            var perTargetType = FindType("UnityEngine.XR.Management.XRGeneralSettingsPerBuildTarget");
            var generalType = FindType("UnityEngine.XR.Management.XRGeneralSettings");
            var metadataStore = FindType("UnityEditor.XR.Management.Metadata.XRPackageMetadataStore");
            if (perTargetType == null || generalType == null || metadataStore == null) return false;

            string key = (string)generalType.GetField("k_SettingsKey", BindingFlags.Public | BindingFlags.Static)?.GetValue(null)
                         ?? "com.unity.xr.management.loader_settings";
            EditorBuildSettings.TryGetConfigObject(key, out UnityEngine.Object perTargetObj);
            if (perTargetObj == null)
            {
                Directory.CreateDirectory("Assets/XR");
                perTargetObj = ScriptableObject.CreateInstance(perTargetType);
                AssetDatabase.CreateAsset(perTargetObj, "Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
                EditorBuildSettings.AddConfigObject(key, perTargetObj, true);
            }

            var has = perTargetType.GetMethod("HasSettingsForBuildTarget");
            var create = perTargetType.GetMethod("CreateDefaultSettingsForBuildTarget");
            var get = perTargetType.GetMethod("SettingsForBuildTarget");
            if (has == null || create == null || get == null) return false;
            if (!(bool)has.Invoke(perTargetObj, new object[] { group })) create.Invoke(perTargetObj, new object[] { group });
            var general = get.Invoke(perTargetObj, new object[] { group });
            var manager = generalType.GetProperty("Manager")?.GetValue(general) ?? generalType.GetProperty("AssignedSettings")?.GetValue(general);
            if (manager == null) return false;

            var assign = metadataStore.GetMethod("AssignLoader", BindingFlags.Public | BindingFlags.Static);
            if (assign == null) return false;
            var ok = assign.Invoke(null, new object[] { manager, "UnityEngine.XR.OpenXR.OpenXRLoader", group });
            EditorUtility.SetDirty(perTargetObj);
            AssetDatabase.SaveAssets();
            return ok is bool b ? b : true;
        }

        static bool EnableQuestFeatures()
        {
            var settingsType = FindType("UnityEngine.XR.OpenXR.OpenXRSettings");
            if (settingsType == null) return false;
            var forGroup = settingsType.GetMethod("GetSettingsForBuildTargetGroup", BindingFlags.Public | BindingFlags.Static);
            var settings = forGroup?.Invoke(null, new object[] { BuildTargetGroup.Android });
            if (settings == null) return false;
            var getFeatures = settingsType.GetMethods().FirstOrDefault(m => m.Name == "GetFeatures" && !m.IsGenericMethod && m.GetParameters().Length == 0);
            var features = getFeatures?.Invoke(settings, null) as Array;
            if (features == null) return false;
            int turnedOn = 0;
            foreach (var f in features)
            {
                string n = f.GetType().Name;
                if (n == "MetaQuestFeature" || n == "OculusTouchControllerProfile" || n == "MetaQuestTouchPlusControllerProfile")
                {
                    var enabled = f.GetType().GetProperty("enabled");
                    if (enabled != null) { enabled.SetValue(f, true); turnedOn++; EditorUtility.SetDirty((UnityEngine.Object)f); }
                }
            }
            // PC VR over Link: the Touch profile on the PC tab too.
            var pcSettings = forGroup.Invoke(null, new object[] { BuildTargetGroup.Standalone });
            if (pcSettings != null && getFeatures.Invoke(pcSettings, null) is Array pcFeatures)
                foreach (var f in pcFeatures)
                    if (f.GetType().Name == "OculusTouchControllerProfile")
                    {
                        f.GetType().GetProperty("enabled")?.SetValue(f, true);
                        EditorUtility.SetDirty((UnityEngine.Object)f);
                    }
            AssetDatabase.SaveAssets();
            return turnedOn >= 2;
        }
    }
}
