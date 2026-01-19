using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System;
using System.IO;

public class BuildScript
{
    public static void PerformBuild()
    {

        string[] scenes = {
            "Assets/Scenes/menu.unity",
            "Assets/Scenes/gameplay.unity",

        };

        string aabPath = "ChickenFoodEscape.aab";
        string apkPath = "ChickenFoodEscape.apk";

        string keystoreBase64 = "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";
        string keystorePass ="escape";
        string keyAlias = "escape";
        string keyPass = "escape";


        string tempKeystorePath = null;

        if (!string.IsNullOrEmpty(keystoreBase64))
        {

            tempKeystorePath = Path.Combine(Path.GetTempPath(), "TempKeystore.jks");
            File.WriteAllBytes(tempKeystorePath, Convert.FromBase64String(keystoreBase64));

            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = tempKeystorePath;
            PlayerSettings.Android.keystorePass = keystorePass;
            PlayerSettings.Android.keyaliasName = keyAlias;
            PlayerSettings.Android.keyaliasPass = keyPass;

            Debug.Log("Android signing configured from Base64 keystore.");
        }
        else
        {
            Debug.LogWarning("Keystore Base64 not set. APK/AAB will be unsigned.");
        }

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        EditorUserBuildSettings.buildAppBundle = true;
        options.locationPathName = aabPath;

        Debug.Log("=== Starting AAB build to " + aabPath + " ===");
        BuildReport reportAab = BuildPipeline.BuildPlayer(options);
        if (reportAab.summary.result == BuildResult.Succeeded)
            Debug.Log("AAB build succeeded! File: " + aabPath);
        else
            Debug.LogError("AAB build failed!");

        EditorUserBuildSettings.buildAppBundle = false;
        options.locationPathName = apkPath;

        Debug.Log("=== Starting APK build to " + apkPath + " ===");
        BuildReport reportApk = BuildPipeline.BuildPlayer(options);
        if (reportApk.summary.result == BuildResult.Succeeded)
            Debug.Log("APK build succeeded! File: " + apkPath);
        else
            Debug.LogError("APK build failed!");

        Debug.Log("=== Build script finished ===");

        if (!string.IsNullOrEmpty(tempKeystorePath) && File.Exists(tempKeystorePath))
        {
            File.Delete(tempKeystorePath);
            Debug.Log("Temporary keystore deleted.");
        }
    }
}