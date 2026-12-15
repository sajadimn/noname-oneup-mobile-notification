# Mobile Notification Unity Package

Local notifications for Android and iOS. Compatible with Unity 2021.3 and newer.
No game scripts, singleton, Firebase, UniTask, localization, save system, or other OneUp packages are needed.
The only UPM dependency is `com.unity.mobile.notifications` 2.4.3, installed automatically.
For server push notifications, use the separate `noname-oneup-firebase-notification` package.

## Install

In Package Manager choose **Install package from git URL**:

```text
https://github.com/sajadimn/noname-oneup-mobile-notification.git#1.0.0
```

Or install the release `.tgz` using **Install package from tarball**. Assemblies using an asmdef must reference `Noname.OneUp.MobileNotification`.

## Setup

1. Choose **OneUp > Mobile Notification > Setup**. This creates and selects `Assets/Settings/MobileNotification/Resources/MobileNotificationConfig.asset`. Running it again preserves existing settings. Importing the package alone creates no assets.
2. Set your channel name, description, icon IDs, sound, vibration, and iOS foreground behavior.
3. In **Project Settings > Mobile Notifications > Android**, register your own small/large icon assets using the configured IDs (`iconsmall`, `iconlarge` by default). The package contains no game artwork. Small icons should use Android's white silhouette format.
4. On iOS disable **Request Authorization on App Launch** if you want to control the permission prompt in your own onboarding. Local notifications do not require remote notification registration.

See [Unity's notification settings](https://docs.unity3d.com/Packages/com.unity.mobile.notifications@2.4/manual/Settings.html) for icon setup and optional rescheduling after device restart. Android channel sound/vibration settings are retained by the OS once a channel is created; use a new channel ID when changing defaults. Users can override channel settings.

## Use

```csharp
using System;
using System.Collections;
using Noname.OneUp.Notifications;
using UnityEngine;

public class Reminders : MonoBehaviour
{
    MobileNotificationService notifications;

    void Awake()
    {
        notifications = new MobileNotificationService(
            Resources.Load<MobileNotificationConfig>("MobileNotificationConfig"));
    }

    // StartCoroutine(EnableReminder()) from your own onboarding or button.
    public IEnumerator EnableReminder()
    {
        yield return notifications.RequestPermission();
        if (notifications.Permission != NotificationPermission.Granted) yield break;

        notifications.Schedule(new MobileNotificationRequest(
            1001, "A reminder", "Come back when you have a moment.",
            DateTime.Now.AddHours(24), "reminder"));
    }

    public void CancelReminder() => notifications.Cancel(1001);
}
```

Keep one service per app/configuration. Initialization never requests permission or cancels existing reminders.
`Permission` queries the device's current state. `RequestPermission(callback)` is a coroutine and reports the final state to the optional callback.
An Android runtime permission prompt is needed on Android 13+; older versions still respect app notification settings. The OS can deny permission or delay delivery.

IDs must be positive and stable across sessions. Reusing an ID replaces its pending reminder. `Cancel(id)` removes both pending and delivered reminders with that ID. **`CancelAll()` is app-wide**, including notifications created by other packages: only call it when your app intends that behavior.

Scheduling requires a future time. UTC inputs are converted to device local time; unspecified times are treated as device local. iOS uses a non-repeating time interval; Android uses a fire time. Exact delivery is controlled by the OS; this package does not request exact-alarm access. Scheduled times are not recurring wall-clock appointments and do not track later time-zone changes.

`Schedule()` returns `false` in the Editor and on non-mobile platforms. Permission reports `Unsupported`; cancellation is a safe no-op. It returns `true` on supported devices when submitted to the native API; this is not a guarantee that the OS will display it. There is no automatic scheduling on pause, app exit, or startup. Your project owns those policies, text, localization, and persistence.

For a title plus random body variants, use `MobileNotificationRequest.FromMessages(id, time, messages, replacement, data)`. Entry 0 is the title; remaining entries are bodies. `{data}` is substituted in the selected body without modifying the input list. The optional `data` argument is a separate tap payload, available via Unity's native notification response APIs.

Import the **Example** sample in Package Manager for a button-callable MonoBehaviour. This package uses the namespace `Noname.OneUp.Notifications`; existing global game classes named `MobileNotification` can coexist during migration.

## Device verification

Before shipping, verify Android 13+ permission grant/deny, older Android, iOS grant/deny, scheduling while backgrounded, replacing/cancelling IDs, custom icons, and notification taps on real devices. Editor compilation cannot verify OS delivery.
