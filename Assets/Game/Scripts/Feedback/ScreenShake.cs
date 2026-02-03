using UnityEngine;
using DG.Tweening;

public class ScreenShake : Singleton<ScreenShake>
{
    public Transform cameraTransform;

    public void Shake()
    {
        cameraTransform.DOShakePosition(
            0.12f,
            GameManager.Instance.Config.shakeStrength,
            10,
            90,
            false,
            true
        );
    }
}
