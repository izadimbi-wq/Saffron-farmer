using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.Build;

public static class SaffronFarmerProjectSetup
{
    [MenuItem("Saffron Farmer/Prepare Android Project")]
    public static void Prepare()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "RadkanFarm";
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/RadkanFarm.unity");
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/RadkanFarm.unity", true)
        };

        PlayerSettings.companyName = "Saffron Farmer";
        PlayerSettings.productName = "کشاورز زعفران‌کار";
        PlayerSettings.applicationIdentifier = "com.saffronfarmer.radkan";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = Android最低();
        PlayerSettings.SetApiCompatibilityLevel(NamedBuildTarget.Android, ApiCompatibilityLevel.NET_Standard);

        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
        AssetDatabase.SaveAssets();
        Debug.Log("Saffron Farmer Android project prepared. Open Assets/Scenes/RadkanFarm.unity and press Play.");
    }

    private static Android最低() => Android最低Version();
    private static Android最低Version() => AndroidSdkVersions.AndroidApiLevel26;
}
