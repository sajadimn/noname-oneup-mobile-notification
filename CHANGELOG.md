# Changelog

## 2.1.0

- Notification icons from a config: a small icon, a default large icon and any number of named large icons (for example `heart`), registered in Project Settings > Mobile Notifications by the package whenever the config or one of its images changes, or from `OneUp/MobileNotification/Apply Icons`.
- The package turns on Read/Write on those images, which Unity needs, and warns when one is not square or too small.

## 2.0.0

- Same structure and names as the project scripts it replaces: `MobileNotification.Instance` with Android and iOS versions, `Init`, `CallNotification`, `CancelAllNotifications`. Global namespace, no UniTask.
- Its own config, loaded from `Resources` with defaults when missing, and created by the package in `Assets/Settings/MobileNotification/Resources`.
- `CancelNotification`, `RequestPermission` with a callback, `HasPermission`, an Editor/other-platform version that only logs.
- The texts list is no longer changed by `{data}`; past times and lists without a body are skipped.
- A separate silent channel for quiet hours on Android; the same notification name replaces on Android and iOS.

## 1.0.0

- First version.
