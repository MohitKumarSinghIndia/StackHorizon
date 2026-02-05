using UnityEngine;
using DG.Tweening;

public class CameraController : Singleton<CameraController>
{
    Vector3 velocity;
    Vector3 initialPos;

    [Header("Shake Camera Child")]
    public Transform cameraTransform;

    void Start()
    {
        initialPos = transform.position;
    }

    void LateUpdate()
    {
        if (GameManager.Instance.State != GameState.Playing)
            return;

        float targetY = GameManager.Instance.Height;

        Vector3 pos = transform.position;

        pos.x = initialPos.x;
        pos.z = initialPos.z;

        pos.y = Mathf.SmoothDamp(
            pos.y,
            targetY,
            ref velocity.y,
            GameManager.Instance.Config.cameraSmooth
        );

        transform.position = pos;
    }

    public void Shake()
    {
        if (cameraTransform == null)
            return;

        cameraTransform.DOComplete();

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
