using System;
using System.Collections;
using System.Globalization;
#if UNITY_ANDROID
using Unity.Notifications.Android;
#endif
#if UNITY_IOS
using Unity.Notifications.iOS;
#endif

namespace Noname.OneUp.Notifications
{
    internal sealed class NativeNotificationPlatform
    {
        private string channelId, smallIcon, largeIcon;
        private bool sound, showInForeground;

        public bool IsSupported
        {
            get
            {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
                return true;
#else
                return false;
#endif
            }
        }

        public NotificationPermission Permission
        {
            get
            {
                if (!IsSupported) return NotificationPermission.Unsupported;
#if UNITY_ANDROID
                switch (AndroidNotificationCenter.UserPermissionToPost)
                {
                    case PermissionStatus.Allowed: return NotificationPermission.Granted;
                    case PermissionStatus.NotRequested: return NotificationPermission.NotRequested;
                    default: return NotificationPermission.Denied;
                }
#elif UNITY_IOS
                switch (iOSNotificationCenter.GetNotificationSettings().AuthorizationStatus)
                {
                    case AuthorizationStatus.Authorized:
                    case AuthorizationStatus.Provisional: return NotificationPermission.Granted;
                    case AuthorizationStatus.NotDetermined: return NotificationPermission.NotRequested;
                    default: return NotificationPermission.Denied;
                }
#else
                return NotificationPermission.Unsupported;
#endif
            }
        }

        public void Initialize(MobileNotificationConfig settings)
        {
            // Snapshot settings: later Inspector edits must not disagree with an already registered channel.
            channelId = settings.channelId;
            smallIcon = settings.smallIcon;
            largeIcon = settings.largeIcon;
            sound = settings.sound;
            showInForeground = settings.showInForeground;
            if (!IsSupported) return;
#if UNITY_ANDROID
            AndroidNotificationCenter.Initialize();
            AndroidNotificationCenter.RegisterNotificationChannel(new AndroidNotificationChannel
            {
                Id = channelId,
                Name = settings.channelName,
                Description = settings.channelDescription,
                Importance = sound ? Importance.Default : Importance.Low,
                EnableVibration = settings.vibration
            });
#endif
        }

        public IEnumerator RequestPermission()
        {
            if (!IsSupported) yield break;
#if UNITY_ANDROID
            var request = new PermissionRequest();
            while (request.Status == PermissionStatus.RequestPending) yield return null;
#elif UNITY_IOS
            var options = AuthorizationOption.Alert | AuthorizationOption.Badge;
            if (sound) options |= AuthorizationOption.Sound;
            using (var request = new AuthorizationRequest(options, false))
                while (!request.IsFinished) yield return null;
#else
            yield break;
#endif
        }

        public void Schedule(MobileNotificationRequest request)
        {
            if (!IsSupported) return;
#if UNITY_ANDROID
            // Cancel first so explicit IDs replace pending reminders consistently across platforms.
            AndroidNotificationCenter.CancelScheduledNotification(request.Id);
            AndroidNotificationCenter.SendNotificationWithExplicitID(new AndroidNotification
            {
                Title = request.Title, Text = request.Body, FireTime = request.FireTime,
                SmallIcon = smallIcon, LargeIcon = largeIcon, IntentData = request.Data
            }, channelId, request.Id);
#elif UNITY_IOS
            var remaining = request.FireTime - DateTime.Now;
            if (remaining <= TimeSpan.Zero) remaining = TimeSpan.FromSeconds(1);
            var presentation = PresentationOption.Alert | PresentationOption.Badge;
            if (sound) presentation |= PresentationOption.Sound;
            iOSNotificationCenter.ScheduleNotification(new iOSNotification
            {
                Identifier = request.Id.ToString(CultureInfo.InvariantCulture),
                Title = request.Title, Body = request.Body, Data = request.Data,
                ShowInForeground = showInForeground,
                ForegroundPresentationOption = presentation,
                SoundType = sound ? NotificationSoundType.Default : NotificationSoundType.None,
                Trigger = new iOSNotificationTimeIntervalTrigger { TimeInterval = remaining, Repeats = false }
            });
#endif
        }

        public void Cancel(int id)
        {
            if (!IsSupported) return;
#if UNITY_ANDROID
            AndroidNotificationCenter.CancelNotification(id);
#elif UNITY_IOS
            var identifier = id.ToString(CultureInfo.InvariantCulture);
            iOSNotificationCenter.RemoveScheduledNotification(identifier);
            iOSNotificationCenter.RemoveDeliveredNotification(identifier);
#endif
        }

        public void CancelAll()
        {
            if (!IsSupported) return;
#if UNITY_ANDROID
            AndroidNotificationCenter.CancelAllNotifications();
#elif UNITY_IOS
            iOSNotificationCenter.RemoveAllScheduledNotifications();
            iOSNotificationCenter.RemoveAllDeliveredNotifications();
#endif
        }
    }
}
