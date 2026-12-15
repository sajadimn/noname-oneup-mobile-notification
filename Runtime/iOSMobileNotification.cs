#if UNITY_IOS
using System;
using System.Collections;
using Unity.Notifications.iOS;
using UnityEngine;

public class iOSMobileNotification : MobileNotification
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void OnRuntimeInitialized()
    {
        MobileNotification.Instance = new iOSMobileNotification();
    }

    public override bool HasPermission
    {
        get
        {
            AuthorizationStatus status = iOSNotificationCenter.GetNotificationSettings().AuthorizationStatus;
            return status == AuthorizationStatus.Authorized || status == AuthorizationStatus.Provisional ||
                   status == AuthorizationStatus.Ephemeral;
        }
    }

    protected override IEnumerator RequestPlatformPermission()
    {
        var options = AuthorizationOption.Alert | AuthorizationOption.Badge | AuthorizationOption.Sound;
        using (var request = new AuthorizationRequest(options, false))
        {
            while (!request.IsFinished)
                yield return null;
        }
    }

    public override void CancelAllNotifications()
    {
        iOSNotificationCenter.RemoveAllScheduledNotifications();
        iOSNotificationCenter.RemoveAllDeliveredNotifications();
    }

    protected override void CancelPlatformNotification(string notificationKey)
    {
        iOSNotificationCenter.RemoveScheduledNotification(notificationKey);
        iOSNotificationCenter.RemoveDeliveredNotification(notificationKey);
    }

    protected override void MakeNotification(string chanelId, string notificationKey, string title, string body,
        DateTime time, bool vibration, string largeIconName)
    {
        var notification = new iOSNotification();
        notification.Identifier = notificationKey;
        notification.Title = title;
        notification.Body = body;
        notification.Data = config.intentData;
        notification.ShowInForeground = config.showInForeground;
        PresentationOption presentationOption = vibration
            ? (PresentationOption.Alert | PresentationOption.Sound)
            : PresentationOption.Alert;
        notification.ForegroundPresentationOption = presentationOption;
        notification.SoundType = vibration ? NotificationSoundType.Default : NotificationSoundType.None;
        notification.CategoryIdentifier = "Category_" + chanelId;
        notification.ThreadIdentifier = "Thread_" + chanelId;
        var timeTrigger = new iOSNotificationTimeIntervalTrigger();
        timeTrigger.TimeInterval = time - DateTime.Now;
        timeTrigger.Repeats = false;
        notification.Trigger = timeTrigger;

        iOSNotificationCenter.ScheduleNotification(notification);
    }
}
#endif
