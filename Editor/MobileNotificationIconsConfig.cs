using System.Collections.Generic;
using UnityEngine;

public class MobileNotificationIconsConfig : ScriptableObject
{
    public const string AssetPath = "Assets/Settings/MobileNotification/Editor/MobileNotificationIconsConfig.asset";

    public Texture2D smallIcon;
    public Texture2D largeIcon;
    public List<MobileNotificationIcon> largeIcons = new List<MobileNotificationIcon>();
}
