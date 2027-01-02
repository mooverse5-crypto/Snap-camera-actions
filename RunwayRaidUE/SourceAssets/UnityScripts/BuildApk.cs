using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.XR.OpenXR.Features;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;

public static class BuildApk
{
    const string Scene = "Assets/RunwayRaid.unity";

    [MenuItem("Runway Raid/Build APK")]
    static void Build()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            Debug.LogError("Switch to Android first: File > Build Profiles > Android > Switch Platform.");
            return;
        }

        PlayerSettings.productName = "Runway Raid";
        PlayerSettings.colorSpace = ColorSpace.Linear;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.runwayraid.game");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel32;

        SetUpRendering();
        SetUpHeadset();

        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        EditorApplication.ExecuteMenuItem("Runway Raid/Build Whole Game");
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), Scene);

        var report = BuildPipeline.BuildPlayer(new[] { Scene }, "RunwayRaid.apk",
            BuildTarget.Android, BuildOptions.None);
        Debug.Log("APK build: " + report.summary.result);
        if (report.summary.result == BuildResult.Succeeded) EditorUtility.RevealInFinder("RunwayRaid.apk");
    }

    static void SetUpRendering()
    {
        if (GraphicsSettings.defaultRenderPipeline == null)
        {
            var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer, "Assets/URP_Renderer.asset");
            var urp = UniversalRenderPipelineAsset.Create(renderer);
            AssetDatabase.CreateAsset(urp, "Assets/URP.asset");
            GraphicsSettings.defaultRenderPipeline = urp;
        }
        QualitySettings.renderPipeline = GraphicsSettings.defaultRenderPipeline;
        AssetDatabase.SaveAssets();
        // reimport so the doll gets URP materials
        AssetDatabase.ImportAsset("Assets/RunwayRaid/Models/Doll.glb", ImportAssetOptions.ForceUpdate);
    }

    static void SetUpHeadset()
    {
        var group = BuildTargetGroup.Android;
        XRGeneralSettingsPerBuildTarget all;
        if (!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out all))
        {
            all = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(all, "Assets/XRSettings.asset");
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, all, true);
        }
        if (!all.HasSettingsForBuildTarget(group)) all.CreateDefaultSettingsForBuildTarget(group);
        if (!all.HasManagerSettingsForBuildTarget(group)) all.CreateDefaultManagerSettingsForBuildTarget(group);
        XRPackageMetadataStore.AssignLoader(all.ManagerSettingsForBuildTarget(group),
            "UnityEngine.XR.OpenXR.OpenXRLoader", group);

        FeatureHelpers.RefreshFeatures(group);
        var openXr = OpenXRSettings.GetSettingsForBuildTargetGroup(group);
        foreach (var feature in openXr.GetFeatures<OpenXRFeature>())
        {
            var name = feature.GetType().Name;
            if (name == "MetaQuestFeature" || name == "OculusTouchControllerProfile")
            {
                feature.enabled = true;
                EditorUtility.SetDirty(feature);
            }
        }
        AssetDatabase.SaveAssets();
    }
}
