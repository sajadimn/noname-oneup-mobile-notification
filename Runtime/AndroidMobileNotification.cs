#if UNITY_ANDROID
using System;
using System.Collections;
using Unity.Notifications.Android;
using UnityEngine;

public class AndroidMobileNotification : MobileNotification
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void OnRuntimeInitialized()
    {
        MobileNotification.Instance = new AndroidMobileNotification();
    }

    public override bool HasPermission => AndroidNotificationCenter.UserPermissionToPost == PermissionStatus.Allowed;

    public override void Init()
    {
        AndroidNotificationCenter.Initialize();
        base.Init();
        Debug.Log("AndroidMobileNotification - Init");
    }

    protected override IEnumerator RequestPlatformPermission()
    {
        var request = new PermissionRequest();
        while (request.Status == PermissionStatus.RequestPending)
            yield return null;
    }

    public override void CancelAllNotifications()
    {
        AndroidNotificationCenter.CancelAllNotifications();
    }

    protected override void CancelPlatformNotification(string notificationKey)
    {
        AndroidNotificationCenter.CancelNotification(GetNotificationId(notificationKey));
    }

    protected override string InitNotification(string type, bool vibration, string addedTypeId)
    {
        var channel = new AndroidNotificationChannel()
        {
            Id = type + addedTypeId + (vibration ? "" : config.silentChannelSuffix),
            Name = vibration ? type : type + " " + config.silentChannelSuffix,
            Importance = vibration ? Importance.Default : Importance.Low,
            EnableVibration = vibration,
            Description = config.channelDescription
        };
        AndroidNotificationCenter.RegisterNotificationChannel(channel);
        return channel.Id;
    }

    protected override void MakeNotification(string chanelId, string notificationKey, string title, string body,
        DateTime time, bool vibration, string largeIconName)
    {
        AndroidNotification notification = new AndroidNotification();
        notification.Title = title;
        notification.Text = body;
        notification.FireTime = time;
        notification.SmallIcon = config.smallIcon;
        notification.LargeIcon = largeIconName;
        notification.IntentData = config.intentData;
        AndroidNotificationCenter.SendNotificationWithExplicitID(notification, chanelId,
            GetNotificationId(notificationKey));
    }
}
#endif
