#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

namespace NovaForge.Editor
{
    /// <summary>
    /// Info.plist keys every NOVAFORGE iOS game needs for App Store Connect.
    /// <c>ITSAppUsesNonExemptEncryption = false</c>: the games only use HTTPS from the OS and SDKs, which is exempt,
    /// so each upload skips the export compliance question.
    /// </summary>
    public static class IosInfoPlistPostprocess
    {
        [PostProcessBuild(900)]
        public static void OnPostprocessBuild(BuildTarget target, string pathToBuiltProject)
        {
            if (target != BuildTarget.iOS) return;
            string plistPath = Path.Combine(pathToBuiltProject, "Info.plist");
            var plist = new PlistDocument();
            plist.ReadFromFile(plistPath);
            plist.root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
            plist.WriteToFile(plistPath);
        }
    }
}
#endif
