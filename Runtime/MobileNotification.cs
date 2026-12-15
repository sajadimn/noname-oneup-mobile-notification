using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class MobileNotification
{
    public static MobileNotification Instance;

    protected MobileNotificationConfig config;

    protected MobileNotification()
    {
        config = MobileNotificationConfig.Load();
    }

    public bool IsInitialized { get; private set; }

    public abstract bool HasPermission { get; }

    public virtual void Init()
    {
        if (IsInitialized)
            return;

        IsInitialized = true;
        Debug.Log("MobileNotification - Init");
        if (config.cancelAllOnInit)
            CancelAllNotifications();

        if (config.requestPermissionOnInit)
            RequestPermission();
    }

    public void RequestPermission(Action<bool> callback = null)
    {
        MobileNotificationRunner.Run(RequestPermissionRoutine(callback));
    }

    private IEnumerator RequestPermissionRoutine(Action<bool> callback)
    {
        yield return RequestPlatformPermission();
        callback?.Invoke(HasPermission);
    }

    public abstract void CancelAllNotifications();

    public void CancelNotification(string notificationType, string addedTypeId = "")
    {
        CancelPlatformNotification(notificationType + addedTypeId);
    }

    public void CallNotification(string notificationType, DateTime time, List<string> notificationData,
        string largeIconName = "", string data = "", string addedTypeId = "")
    {
        Debug.Log("MobileNotification - CallNotification");
        if (notificationData == null || notificationData.Count < 2)
        {
            Debug.LogWarning($"MobileNotification - {notificationType} needs a title and at least one body");
            return;
        }

        if (time <= DateTime.Now)
        {
            Debug.LogWarning($"MobileNotification - {notificationType} time {time} is not in the future");
            return;
        }

        string notificationKey = notificationType + addedTypeId;
        bool vibration = time.Hour >= config.silentBeforeHour;
        string notificationId = InitNotification(notificationType, vibration, addedTypeId);
        int random = UnityEngine.Random.Range(1, notificationData.Count);
        string body = notificationData[random].Replace("{data}", data ?? "");
        string largeIcon = string.IsNullOrEmpty(largeIconName) ? config.largeIcon : largeIconName;
        MakeNotification(notificationId, notificationKey, notificationData[0], body, time, vibration, largeIcon);
    }

    protected abstract IEnumerator RequestPlatformPermission();

    protected abstract void CancelPlatformNotification(string notificationKey);

    protected virtual string InitNotification(string type, bool vibration, string addedTypeId)
    {
        return type + addedTypeId;
    }

    protected abstract void MakeNotification(string chanelId, string notificationKey, string title, string body,
        DateTime time, bool vibration, string largeIconName);

    protected static int GetNotificationId(string notificationKey)
    {
        unchecked
        {
            int hash = (int)2166136261;
            foreach (char character in notificationKey)
                hash = (hash ^ character) * 16777619;

            return (hash & int.MaxValue) == 0 ? 1 : hash & int.MaxValue;
        }
    }
}
