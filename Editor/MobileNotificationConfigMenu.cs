using UnityEditor;

public static class MobileNotificationConfigMenu
{
    [MenuItem("OneUp/MobileNotification/Configs/Notification")]
    private static void OpenConfig()
    {
        Open(MobileNotificationConfig.AssetPath);
    }

    [MenuItem("OneUp/MobileNotification/Configs/Icons")]
    private static void OpenIcons()
    {
        Open(MobileNotificationIconsConfig.AssetPath);
    }

    private static void Open(string path)
    {
        MobileNotificationConfigGenerator.Generate();
        UnityEngine.Object asset = AssetDatabase.LoadMainAssetAtPath(path);
        Selection.activeObject = asset;
        EditorGUIUtility.PingObject(asset);
    }
}
