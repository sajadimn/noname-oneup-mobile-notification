using System;
using System.Collections;
using UnityEngine;

namespace Noname.OneUp.Notifications
{
    public enum NotificationPermission { NotRequested, Granted, Denied, Unsupported }

    /// <summary>Owns notification operations only. Your project decides what and when to send.</summary>
    public sealed class MobileNotificationService
    {
        private readonly NativeNotificationPlatform platform;
        public bool IsSupported => platform.IsSupported;
        public NotificationPermission Permission => platform.Permission;

        public MobileNotificationService(MobileNotificationConfig config)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));
            config.Validate();
            platform = new NativeNotificationPlatform();
            platform.Initialize(config);
        }

        /// <summary>Run with StartCoroutine. Permission is requested only here, never during initialization.</summary>
        public IEnumerator RequestPermission(Action<NotificationPermission> completed = null)
        {
            yield return platform.RequestPermission();
            completed?.Invoke(Permission);
        }

        /// <summary>Returns false on unsupported platforms (including Editor). Invalid inputs throw.</summary>
        public bool Schedule(MobileNotificationRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (request.FireTime <= DateTime.Now)
                throw new ArgumentOutOfRangeException(nameof(request), "The notification must be in the future.");
            if (!IsSupported) return false;
            platform.Schedule(request);
            return true;
        }

        public void Cancel(int id)
        {
            if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
            platform.Cancel(id);
        }

        /// <summary>App-wide: includes notifications scheduled outside this package. Call explicitly.</summary>
        public void CancelAll() => platform.CancelAll();
    }

}
