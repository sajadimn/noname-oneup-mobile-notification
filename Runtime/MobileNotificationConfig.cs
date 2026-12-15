using System;
using UnityEngine;

namespace Noname.OneUp.Notifications
{
    [CreateAssetMenu(menuName = "OneUp/Mobile Notification Config", fileName = "MobileNotificationConfig")]
    public sealed class MobileNotificationConfig : ScriptableObject
    {
        public string channelId = "reminders";
        public string channelName = "Reminders";
        [TextArea] public string channelDescription = "Scheduled reminders";
        [Tooltip("Register this ID in Project Settings > Mobile Notifications > Android.")]
        public string smallIcon = "iconsmall";
        public string largeIcon = "iconlarge";
        public bool sound = true;
        public bool vibration = true;
        public bool showInForeground = true;

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(channelId))
                throw new ArgumentException("A notification channel ID is required.");
            if (string.IsNullOrWhiteSpace(channelName))
                throw new ArgumentException("A notification channel name is required.");
        }
    }
}
