using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform followTarget;
    Vector3 velocity;

    void LateUpdate()
    {
        if (followTarget == null) return;

        float targetY = followTarget.position.y +
                        GameManager.Instance.Config.cameraYOffset;

        Vector3 pos = transform.position;
        pos.y = Mathf.SmoothDamp(
            pos.y,
            targetY,
            ref velocity.y,
            GameManager.Instance.Config.cameraSmooth
        );

        transform.position = pos;
    }
}
