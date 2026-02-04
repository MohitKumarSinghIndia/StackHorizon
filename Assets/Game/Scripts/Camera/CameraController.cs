using UnityEngine;

public class CameraController : MonoBehaviour
{
    Vector3 velocity;

    //void LateUpdate()
    //{
    //    if (GameManager.Instance.State != GameState.Playing)
    //        return;

    //    float targetY =
    //        GameManager.Instance.Height *
    //        GameManager.Instance.Config.blockHeight +
    //        GameManager.Instance.Config.cameraYOffset;

    //    Vector3 pos = transform.position;
    //    pos.y = Mathf.SmoothDamp(
    //        pos.y,
    //        targetY,
    //        ref velocity.y,
    //        GameManager.Instance.Config.cameraSmooth
    //    );

    //    transform.position = pos;
    //}
}
