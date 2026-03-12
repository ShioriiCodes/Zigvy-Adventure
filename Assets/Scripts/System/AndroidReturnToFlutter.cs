using UnityEngine;

/// <summary>
/// Sends level result JSON to Flutter and closes the Unity activity on Android.
/// Intent extra key: "unity_result". In Editor, logs the result only.
/// </summary>
public static class AndroidReturnToFlutter
{
    /// <summary>
    /// Call with JSON string (e.g. {"level":1,"status":"win"}).
    /// Editor: logs and returns. Android: sets activity result and finishes.
    /// </summary>
    public static void FinishAndReturn(string json)
    {
        if (string.IsNullOrEmpty(json))
            return;

#if UNITY_EDITOR
        Debug.Log($"[LevelFinish] Would return to Flutter: {json}");
        return;
#elif UNITY_ANDROID
        try
        {
            using (AndroidJavaObject unityPlayer = new AndroidJavaObject("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                if (currentActivity == null) return;
                using (AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent"))
                {
                    intent.Call<AndroidJavaObject>("putExtra", "unity_result", json);
                    currentActivity.Call("setResult", -1, intent);
                    currentActivity.Call("finish");
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[AndroidReturnToFlutter] {e.Message}");
        }
#endif
    }
}
