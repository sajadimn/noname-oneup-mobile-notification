using System;
using System.Collections;
using Noname.OneUp.Notifications;
using UnityEngine;

public sealed class NotificationExample : MonoBehaviour
{
    [SerializeField] private MobileNotificationConfig config = null;
    private MobileNotificationService service;

    private void Awake()
    {
        service = new MobileNotificationService(config != null
            ? config : Resources.Load<MobileNotificationConfig>("MobileNotificationConfig"));
    }

    // Connect to your own consent/onboarding button. No prompt is shown automatically.
    public void EnableReminder() => StartCoroutine(EnableReminderRoutine());

    private IEnumerator EnableReminderRoutine()
    {
        yield return service.RequestPermission();
        if (service.Permission == NotificationPermission.Granted)
            service.Schedule(new MobileNotificationRequest(1001, "A reminder", "Come back when you have a moment.",
                DateTime.Now.AddHours(24), "reminder"));
    }

    public void CancelReminder() => service.Cancel(1001);
}
