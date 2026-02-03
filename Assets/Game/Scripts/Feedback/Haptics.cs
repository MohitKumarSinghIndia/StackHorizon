using UnityEngine;

public static class Haptics
{
    public static void Light()
    {
#if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }
}
