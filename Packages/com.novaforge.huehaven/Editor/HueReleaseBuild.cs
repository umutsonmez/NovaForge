using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace NovaForge.HueHaven.Editor
{
    /// <summary>
    /// Hue Haven builds. Secrets never live in the project: keystore path and passwords come from environment variables
    /// (NF_KEYSTORE, NF_KEYSTORE_PASS, NF_KEY_ALIAS, NF_KEY_PASS; optional NF_VERSION_CODE, NF_VERSION_NAME).
    /// Release builds refuse to start while AdMob still has test or empty ids, so a build without revenue never ships.
    /// Batch: -executeMethod NovaForge.HueHaven.Editor.HueReleaseBuild.BuildTestApk | BuildAab | BuildIos
    /// </summary>
    public static class HueReleaseBuild
    {
        public const string OutputDir = "Builds";

        /// <summary>Development APK for the phone (test ads, IL2CPP ARM64).</summary>
        [MenuItem("NOVAFORGE/Hue Haven/Build Test APK")]
        public static void BuildTestApk()
        {
            int code = 1;
            try
            {
                HueSceneBuilder.BuildScene();
                var android = NamedBuildTarget.Android;
                PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
                EditorUserBuildSettings.buildAppBundle = false;
                Directory.CreateDirectory(OutputDir);
                string path = $"{OutputDir}/HueHaven-dev.apk";
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { HueSceneBuilder.ScenePath },
                    locationPathName = path,
                    target = BuildTarget.Android,
                    options = BuildOptions.Development,
                });
                Debug.Log($"[HueHaven] APK result={report.summary.result} path={path} size={report.summary.totalSize}");
                code = report.summary.result == BuildResult.Succeeded ? 0 : 1;
            }
            catch (Exception e) { Debug.LogError("[HueHaven] " + e); }
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }

        [MenuItem("NOVAFORGE/Hue Haven/Build Release AAB (Google Play)")]
        public static void BuildAab()
        {
            int code = 1;
            try { code = RunAab() ? 0 : 1; }
            catch (Exception e) { Debug.LogError("[Release] " + e.Message); }
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }

        private static bool RunAab()
        {
            CheckAds(android: true);
            string keystore = Env("NF_KEYSTORE"), storePass = Env("NF_KEYSTORE_PASS"), alias = Env("NF_KEY_ALIAS"), keyPass = Env("NF_KEY_PASS");
            if (keystore == null || storePass == null || alias == null || keyPass == null)
                throw new InvalidOperationException("Set NF_KEYSTORE, NF_KEYSTORE_PASS, NF_KEY_ALIAS and NF_KEY_PASS.");
            if (!File.Exists(keystore)) throw new FileNotFoundException("Keystore not found: " + keystore);
            HueSceneBuilder.BuildScene();
            var android = NamedBuildTarget.Android;
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            int versionCode = int.TryParse(Env("NF_VERSION_CODE"), out var vc) ? vc : PlayerSettings.Android.bundleVersionCode + 1;
            PlayerSettings.Android.bundleVersionCode = versionCode;
            if (Env("NF_VERSION_NAME") is string vn) PlayerSettings.bundleVersion = vn;
            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = keystore;
            PlayerSettings.Android.keystorePass = storePass;
            PlayerSettings.Android.keyaliasName = alias;
            PlayerSettings.Android.keyaliasPass = keyPass;
            bool bundle = EditorUserBuildSettings.buildAppBundle;
            EditorUserBuildSettings.buildAppBundle = true;
            // Native debug symbols (…symbols.zip next to the .aab): upload with the release so Play's crash and ANR
            // reports are readable.
            EditorUserBuildSettings.androidCreateSymbols = AndroidCreateSymbols.Public;
            try
            {
                Directory.CreateDirectory(OutputDir + "/Release");
                string path = $"{OutputDir}/Release/HueHaven-{PlayerSettings.bundleVersion}-{versionCode}.aab";
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { HueSceneBuilder.ScenePath },
                    locationPathName = path,
                    target = BuildTarget.Android,
                    options = BuildOptions.None,
                });
                bool ok = report.summary.result == BuildResult.Succeeded;
                Debug.Log($"[Release] result={report.summary.result} path={path} versionCode={versionCode}");
                if (!ok) PlayerSettings.Android.bundleVersionCode = versionCode - 1;
                return ok;
            }
            finally
            {
                EditorUserBuildSettings.buildAppBundle = bundle;
                PlayerSettings.Android.keystorePass = "";
                PlayerSettings.Android.keyaliasPass = "";
                PlayerSettings.Android.keystoreName = "";
                PlayerSettings.Android.keyaliasName = "";
                PlayerSettings.Android.useCustomKeystore = false;
                AssetDatabase.SaveAssets();
            }
        }

        [MenuItem("NOVAFORGE/Hue Haven/Build Release Xcode Project (iOS)")]
        public static void BuildIos()
        {
            int code = 1;
            try
            {
                CheckAds(android: false);
                HueSceneBuilder.BuildScene();
                PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
                PlayerSettings.iOS.targetOSVersionString = "15.0";
                if (Env("NF_APPLE_TEAM_ID") is string team)
                {
                    PlayerSettings.iOS.appleDeveloperTeamID = team;
                    PlayerSettings.iOS.appleEnableAutomaticSigning = true;
                }
                if (Env("NF_VERSION_NAME") is string vn) PlayerSettings.bundleVersion = vn;
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { HueSceneBuilder.ScenePath },
                    locationPathName = OutputDir + "/iOS",
                    target = BuildTarget.iOS,
                    options = BuildOptions.None,
                });
                code = report.summary.result == BuildResult.Succeeded ? 0 : 1;
            }
            catch (Exception e) { Debug.LogError("[Release] " + e.Message); }
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }

        /// <summary>Batch / menu check of the release ad setup on both platforms, without building.</summary>
        [MenuItem("NOVAFORGE/Hue Haven/Check Release Ad Ids", priority = 40)]
        public static void VerifyAds()
        {
            int code = 0;
            foreach (bool android in new[] { true, false })
            {
                try { CheckAds(android); Debug.Log($"[Release] {(android ? "Android" : "iOS")} ad ids OK."); }
                catch (Exception e) { Debug.LogError("[Release] " + e.Message); code = 1; }
            }
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }

        private static void CheckAds(bool android)
        {
            var gma = AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset");
            string appId = gma == null ? null : new SerializedObject(gma).FindProperty(android ? "adMobAndroidAppId" : "adMobIOSAppId")?.stringValue;
            if (string.IsNullOrWhiteSpace(appId) || appId.StartsWith("ca-app-pub-3940256099942544", StringComparison.Ordinal))
                throw new InvalidOperationException("AdMob app id is still the test id: set it in Assets > Google Mobile Ads > Settings.");
            var units = AssetDatabase.LoadAssetAtPath<ScriptableObject>(HueSceneBuilder.AdMobSettingsPath);
            var so = units == null ? null : new SerializedObject(units);
            string p = android ? "android" : "ios";
            string rewarded = so?.FindProperty(p + "Rewarded")?.stringValue, inter = so?.FindProperty(p + "Interstitial")?.stringValue;
            if (string.IsNullOrWhiteSpace(rewarded) || string.IsNullOrWhiteSpace(inter)
                || rewarded.StartsWith("ca-app-pub-3940256099942544", StringComparison.Ordinal) || inter.StartsWith("ca-app-pub-3940256099942544", StringComparison.Ordinal))
                throw new InvalidOperationException($"Real {p} rewarded / interstitial ad unit ids missing in {HueSceneBuilder.AdMobSettingsPath}.");
            // App id "ca-app-pub-<publisher>~<app>", unit ids "ca-app-pub-<publisher>/<unit>": all from the same account.
            string publisher = appId.Split('~')[0];
            if (!appId.Contains("~") || rewarded.Split('/')[0] != publisher || inter.Split('/')[0] != publisher || !rewarded.Contains("/") || !inter.Contains("/"))
                throw new InvalidOperationException($"{p}: app id and ad unit ids do not match (app {appId}, rewarded {rewarded}, interstitial {inter}).");
        }

        private static string Env(string name)
        {
            var v = Environment.GetEnvironmentVariable(name);
            return string.IsNullOrWhiteSpace(v) ? null : v;
        }
    }
}
