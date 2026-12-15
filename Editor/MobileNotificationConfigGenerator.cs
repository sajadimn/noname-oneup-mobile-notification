using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class MobileNotificationConfigGenerator
{
    static MobileNotificationConfigGenerator()
    {
        EditorApplication.delayCall += Generate;
    }

    [MenuItem("OneUp/MobileNotification/Create Missing Configs")]
    public static void Generate()
    {
        CreateFolder("Assets", "Settings");
        CreateFolder("Assets/Settings", "MobileNotification");
        CreateFolder("Assets/Settings/MobileNotification", "Resources");
        CreateFolder("Assets/Settings/MobileNotification", "Editor");
        Create<MobileNotificationConfig>(MobileNotificationConfig.AssetPath);
        Create<MobileNotificationIconsConfig>(MobileNotificationIconsConfig.AssetPath);
    }

    private static void CreateFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder($"{parent}/{name}"))
            AssetDatabase.CreateFolder(parent, name);
    }

    private static void Create<T>(string path) where T : ScriptableObject
    {
        if (!string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path, AssetPathToGUIDOptions.OnlyExistingAssets)))
            return;

        AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<T>(), path);
        Debug.Log($"MobileNotificationConfigGenerator - Created {path}");
    }
}
