using System.IO;
using System.Xml;
using UnityEditor.Android;

namespace NovaForge.HueHaven.Editor
{
    /// <summary>
    /// Hue Haven's audience includes children (Google Play Families policy) and every user is treated as a child, so the
    /// advertising ID must not be sent. The Google Mobile Ads SDK merges <c>com.google.android.gms.permission.AD_ID</c>
    /// and the Privacy Sandbox ad id / attribution / topics permissions into the app; this marks them
    /// <c>tools:node="remove"</c> in the launcher (application) manifest, which has the highest priority in the Gradle
    /// manifest merger.
    /// </summary>
    public sealed class HueAndroidManifestPostprocess : IPostGenerateGradleAndroidProject
    {
        public static readonly string[] RemovedPermissions =
        {
            "com.google.android.gms.permission.AD_ID",
            "android.permission.ACCESS_ADSERVICES_AD_ID",
            "android.permission.ACCESS_ADSERVICES_ATTRIBUTION",
            "android.permission.ACCESS_ADSERVICES_TOPICS",
        };
        private const string AndroidNs = "http://schemas.android.com/apk/res/android";
        private const string ToolsNs = "http://schemas.android.com/tools";

        public int callbackOrder => 1000;

        public void OnPostGenerateGradleAndroidProject(string unityLibraryPath)
        {
            string manifest = Path.Combine(unityLibraryPath, "..", "launcher", "src", "main", "AndroidManifest.xml");
            if (!File.Exists(manifest)) throw new FileNotFoundException("Launcher manifest not found", manifest);
            foreach (var p in RemovedPermissions) RemovePermission(manifest, p);
        }

        /// <summary>Adds (once) <c>&lt;uses-permission android:name=… tools:node="remove"/&gt;</c> to the manifest.</summary>
        public static void RemovePermission(string manifestPath, string permission)
        {
            var doc = new XmlDocument { PreserveWhitespace = false };
            doc.Load(manifestPath);
            var root = doc.DocumentElement;
            if (root.GetAttribute("xmlns:tools") != ToolsNs) root.SetAttribute("xmlns:tools", ToolsNs);
            foreach (XmlElement e in root.GetElementsByTagName("uses-permission"))
            {
                if (e.GetAttribute("name", AndroidNs) != permission) continue;
                e.SetAttribute("node", ToolsNs, "remove");
                doc.Save(manifestPath);
                return;
            }
            var perm = doc.CreateElement("uses-permission");
            perm.SetAttribute("name", AndroidNs, permission);
            perm.SetAttribute("node", ToolsNs, "remove");
            root.PrependChild(perm);
            doc.Save(manifestPath);
        }
    }
}
