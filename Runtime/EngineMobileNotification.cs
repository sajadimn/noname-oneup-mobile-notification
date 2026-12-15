#if !UNITY_ANDROID && !UNITY_IOS
using System;
using System.Collections;
using UnityEngine;

public class EngineMobileNotification : MobileNotification
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void OnRuntimeInitialized()
    {
        MobileNotification.Instance = new EngineMobileNotification();
    }

    public override bool HasPermission => false;

    protected override IEnumerator RequestPlatformPermission()
    {
        yield break;
    }

    public override void CancelAllNotifications()
    {
    }

    protected override void CancelPlatformNotification(string notificationKey)
    {
    }

    protected override void MakeNotification(string chanelId, string notificationKey, string title, string body,
        DateTime time, bool vibration, string largeIconName)
    {
        Debug.Log($"EngineMobileNotification - {notificationKey} at {time}: {title} / {body}");
    }
}
#endif
