using UnityEngine;

public class MobileNotificationConfig : ScriptableObject
{
    public const string ResourcePath = "MobileNotificationConfig";
    public const string AssetPath = "Assets/Settings/MobileNotification/Resources/MobileNotificationConfig.asset";

    public bool cancelAllOnInit = true;
    public bool requestPermissionOnInit = true;
    public int silentBeforeHour = 8;
    public string silentChannelSuffix = "Silent";
    public string channelDescription = "AndroidNotification";
    public string smallIcon = "iconsmall";
    public string largeIcon = "iconlarge";
    public string intentData = "OpenApp";
    public bool showInForeground = true;

    public static MobileNotificationConfig Load()
    {
        MobileNotificationConfig config = Resources.Load<MobileNotificationConfig>(ResourcePath);
        return config != null ? config : CreateInstance<MobileNotificationConfig>();
    }
}
