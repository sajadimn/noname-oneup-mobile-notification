using UnityEditor;
using UnityEngine;

namespace Noname.OneUp.Notifications.Editor
{
    public static class MobileNotificationSetup
    {
        public const string ConfigPath = "Assets/Settings/MobileNotification/Resources/MobileNotificationConfig.asset";

        [MenuItem("OneUp/Mobile Notification/Setup")]
        public static void Setup()
        {
            var config = AssetDatabase.LoadAssetAtPath<MobileNotificationConfig>(ConfigPath);
            if (config == null)
            {
                EnsureFolder("Assets/Settings");
                EnsureFolder("Assets/Settings/MobileNotification");
                EnsureFolder("Assets/Settings/MobileNotification/Resources");
                config = ScriptableObject.CreateInstance<MobileNotificationConfig>();
                AssetDatabase.CreateAsset(config, ConfigPath);
            }
            Selection.activeObject = config;
            EditorGUIUtility.PingObject(config);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int slash = path.LastIndexOf('/');
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
        }
    }
}
