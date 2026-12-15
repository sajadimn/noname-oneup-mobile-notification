# Changelog

## 2.0.0

- Same structure and names as the project scripts it replaces: `MobileNotification.Instance` with Android and iOS versions, `Init`, `CallNotification`, `CancelAllNotifications`. Global namespace, no UniTask.
- Its own config, loaded from `Resources` with defaults when missing, and created by the package in `Assets/Settings/MobileNotification/Resources`.
- `CancelNotification`, `RequestPermission` with a callback, `HasPermission`, an Editor/other-platform version that only logs.
- The texts list is no longer changed by `{data}`; past times and lists without a body are skipped.
- A separate silent channel for quiet hours on Android; the same notification name replaces on Android and iOS.

## 1.0.0

- First version.
