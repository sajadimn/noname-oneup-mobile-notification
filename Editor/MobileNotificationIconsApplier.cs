using System.Collections.Generic;
using System.IO;
using Unity.Notifications;
using UnityEditor;
using UnityEngine;

public static class MobileNotificationIconsApplier
{
    private const int SmallIconMinSize = 48;
    private const int LargeIconMinSize = 192;
    private const string SettingsPath = "ProjectSettings/NotificationsSettings.asset";

    [MenuItem("OneUp/MobileNotification/Apply Icons")]
    public static void Apply()
    {
        MobileNotificationIconsConfig icons =
            AssetDatabase.LoadAssetAtPath<MobileNotificationIconsConfig>(MobileNotificationIconsConfig.AssetPath);
        if (icons == null)
            return;

        MobileNotificationConfig config = MobileNotificationConfig.Load();
        Register(config.smallIcon, icons.smallIcon, NotificationIconType.Small);
        Register(config.largeIcon, icons.largeIcon, NotificationIconType.Large);
        foreach (MobileNotificationIcon icon in icons.largeIcons)
            Register(icon.id, icon.texture, NotificationIconType.Large);
    }

    public static bool UsesAny(string[] paths)
    {
        HashSet<string> iconPaths = IconPaths();
        foreach (string path in paths)
            if (iconPaths.Contains(path))
                return true;

        return false;
    }

    private static HashSet<string> IconPaths()
    {
        HashSet<string> paths = new HashSet<string> { MobileNotificationIconsConfig.AssetPath };
        MobileNotificationIconsConfig icons =
            AssetDatabase.LoadAssetAtPath<MobileNotificationIconsConfig>(MobileNotificationIconsConfig.AssetPath);
        if (icons == null)
            return paths;

        paths.Add(AssetDatabase.GetAssetPath(icons.smallIcon));
        paths.Add(AssetDatabase.GetAssetPath(icons.largeIcon));
        foreach (MobileNotificationIcon icon in icons.largeIcons)
            paths.Add(AssetDatabase.GetAssetPath(icon.texture));

        paths.Remove("");
        return paths;
    }

    private static void Register(string id, Texture2D texture, NotificationIconType type)
    {
        if (string.IsNullOrEmpty(id) || texture == null)
            return;

        MakeReadable(texture);
        int minSize = type == NotificationIconType.Small ? SmallIconMinSize : LargeIconMinSize;
        if (texture.width != texture.height || texture.width < minSize)
            Debug.LogWarning(
                $"MobileNotificationIconsApplier - {id} must be square and at least {minSize}x{minSize} (it is {texture.width}x{texture.height})");

        if (IsRegistered(id, texture, type))
            return;

        for (int i = Count(id); i > 0; i--)
            NotificationSettings.AndroidSettings.RemoveDrawableResource(id);

        NotificationSettings.AndroidSettings.AddDrawableResource(id, texture, type);
        Debug.Log($"MobileNotificationIconsApplier - Registered {id}");
    }

    private static void MakeReadable(Texture2D texture)
    {
        TextureImporter importer = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(texture)) as TextureImporter;
        if (importer == null || (importer.isReadable && importer.npotScale == TextureImporterNPOTScale.None))
            return;

        importer.isReadable = true;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.SaveAndReimport();
    }

    private static bool IsRegistered(string id, Texture2D texture, NotificationIconType type)
    {
        string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(texture));
        int count = 0;
        bool same = false;
        foreach (MobileNotificationDrawable drawable in Drawables())
        {
            if (drawable.Id != id)
                continue;

            count++;
            same = drawable.Asset.guid == guid && drawable.Type == (int)type;
        }

        return count == 1 && same;
    }

    private static int Count(string id)
    {
        int count = 0;
        foreach (MobileNotificationDrawable drawable in Drawables())
            if (drawable.Id == id)
                count++;

        return count;
    }

    private static List<MobileNotificationDrawable> Drawables()
    {
        if (!File.Exists(SettingsPath))
            return new List<MobileNotificationDrawable>();

        MobileNotificationSettingsFile settings = JsonUtility.FromJson<MobileNotificationSettingsFile>(File.ReadAllText(SettingsPath));
        return settings?.MonoBehaviour?.DrawableResources ?? new List<MobileNotificationDrawable>();
    }
}
