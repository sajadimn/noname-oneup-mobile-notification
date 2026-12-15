using System.Collections;
using UnityEngine;

public class MobileNotificationRunner : MonoBehaviour
{
    private static MobileNotificationRunner instance;

    public static void Run(IEnumerator routine)
    {
        if (instance == null)
        {
            GameObject runner = new GameObject(nameof(MobileNotificationRunner));
            runner.hideFlags = HideFlags.HideAndDontSave;
            DontDestroyOnLoad(runner);
            instance = runner.AddComponent<MobileNotificationRunner>();
        }

        instance.StartCoroutine(routine);
    }
}
