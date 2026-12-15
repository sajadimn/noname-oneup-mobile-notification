using System;
using System.Collections.Generic;

namespace Noname.OneUp.Notifications
{
    /// <summary>A one-time reminder. Reuse the ID to replace the same scheduled reminder.</summary>
    public sealed class MobileNotificationRequest
    {
        public int Id { get; }
        public string Title { get; }
        public string Body { get; }
        public DateTime FireTime { get; }
        public string Data { get; }

        public MobileNotificationRequest(int id, string title, string body, DateTime fireTime, string data = "")
        {
            if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id), "Use a stable, positive notification ID.");
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("A title is required.", nameof(title));
            if (string.IsNullOrWhiteSpace(body)) throw new ArgumentException("A body is required.", nameof(body));
            Id = id;
            Title = title;
            Body = body;
            // Unspecified times are interpreted as device local time; UTC values are converted.
            FireTime = fireTime.Kind == DateTimeKind.Utc ? fireTime.ToLocalTime() : fireTime;
            Data = data ?? "";
        }

        /// <summary>Index 0 is the title; remaining entries are body variants. Never modifies the supplied list.</summary>
        public static MobileNotificationRequest FromMessages(int id, DateTime fireTime,
            IReadOnlyList<string> messages, string replacement = "", string data = "")
        {
            if (messages == null) throw new ArgumentNullException(nameof(messages));
            if (messages.Count < 2) throw new ArgumentException("Supply a title and at least one body.", nameof(messages));
            for (int i = 0; i < messages.Count; i++)
                if (string.IsNullOrWhiteSpace(messages[i]))
                    throw new ArgumentException("Messages cannot contain empty entries.", nameof(messages));
            var body = messages[UnityEngine.Random.Range(1, messages.Count)].Replace("{data}", replacement ?? "");
            return new MobileNotificationRequest(id, messages[0], body, fireTime, data);
        }
    }
}
