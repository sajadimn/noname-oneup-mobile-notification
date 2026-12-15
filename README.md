Mobile Notification Unity Package
===

## Description
Local notifications for Android and iOS. It needs no other OneUp package and no UniTask.

- `MobileNotification.Instance`: set before the first scene loads (Android, iOS, or an Editor/other-platform version that only logs).
- `Init()`: call it once at boot. Safe to call twice. Cancels every notification of the app and asks for permission, unless the config turns these off.
- `CallNotification(type, time, texts, largeIconName, data, addedTypeId)`: `texts[0]` is the title, one of the others is picked at random as the body, and `{data}` in it is replaced by `data` (the list itself is not changed). `type + addedTypeId` names the notification: a new one with the same name replaces it. A time in the past or a list without a body is skipped with a warning. Before `silentBeforeHour` it has no sound or vibration.
- `CancelNotification(type, addedTypeId)`, `CancelAllNotifications()` (app-wide).
- `RequestPermission(granted => …)`, `HasPermission`, `IsInitialized`.

## Dependencies
- `com.unity.mobile.notifications` 2.4.3 (installed with this package).

## How to use
1. Add this package. It creates `Assets/Settings/MobileNotification/Resources/MobileNotificationConfig.asset` (`OneUp/MobileNotification/Configs/Notification`). Without the asset the defaults are used.
2. In the config set: cancel all at `Init`, ask permission at `Init`, the silent hour, the silent channel suffix, the channel description, small and large icon names, the tap data and showing in foreground (iOS).
3. Icons (Android): in `OneUp/MobileNotification/Configs/Icons` set the small icon (white shape on transparent, square, at least 48 px), the default large icon (square, at least 192 px) and any other large icons with a name, for example `heart`. The package registers them in **Project Settings > Mobile Notifications** with the names from the notification config (`iconsmall`, `iconlarge`) and the names you gave, and turns on Read/Write on those images. Use a named one with `CallNotification(type, time, texts, "heart")`. Icons you registered there by hand with other names stay; one removed from the config stays registered until you remove it there.
4. On iOS turn off **Request Authorization on App Launch** if you ask with `RequestPermission`. iOS always shows the app icon.
5. Call `MobileNotification.Instance.Init();` at boot, then schedule your notifications, for example when the app pauses.

## Notes
- Android: each type gets its own channel, `type + addedTypeId`, and a second channel with the silent suffix for the quiet hours, because Android keeps a channel's sound and vibration once it is made.
- Android and iOS use the same name for a notification, so scheduling or cancelling a type works the same on both.
- Check permission grant/deny, quiet hours, replace and cancel, icons and taps on real devices.
