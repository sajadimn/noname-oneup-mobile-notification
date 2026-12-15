using UnityEditor;

public static class MobileNotificationConfigMenu
{
    [MenuItem("OneUp/MobileNotification/Configs/Notification")]
    private static void OpenConfig()
    {
        MobileNotificationConfigGenerator.Generate();
        UnityEngine.Object asset = AssetDatabase.LoadMainAssetAtPath(MobileNotificationConfig.AssetPath);
        Selection.activeObject = asset;
        EditorGUIUtility.PingObject(asset);
    }
}
