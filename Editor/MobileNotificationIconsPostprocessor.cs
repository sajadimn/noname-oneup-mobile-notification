using UnityEditor;

public class MobileNotificationIconsPostprocessor : AssetPostprocessor
{
    private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets,
        string[] movedFromAssetPaths)
    {
        if (!MobileNotificationIconsApplier.UsesAny(importedAssets))
            return;

        EditorApplication.delayCall -= MobileNotificationIconsApplier.Apply;
        EditorApplication.delayCall += MobileNotificationIconsApplier.Apply;
    }
}
