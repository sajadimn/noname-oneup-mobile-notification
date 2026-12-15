using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MobileNotificationIcon
{
    public string id;
    public Texture2D texture;
}

[Serializable]
public class MobileNotificationSettingsFile
{
    public MobileNotificationSettingsData MonoBehaviour = new MobileNotificationSettingsData();
}

[Serializable]
public class MobileNotificationSettingsData
{
    public List<MobileNotificationDrawable> DrawableResources = new List<MobileNotificationDrawable>();
}

[Serializable]
public class MobileNotificationDrawable
{
    public string Id;
    public int Type;
    public MobileNotificationAssetReference Asset = new MobileNotificationAssetReference();
}

[Serializable]
public class MobileNotificationAssetReference
{
    public string guid;
}
