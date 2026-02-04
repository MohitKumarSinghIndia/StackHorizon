using UnityEngine;

public class CraneController : MonoBehaviour
{
    public static CraneController Instance;

    public Transform hookPoint;

    float direction = 1f;
    float startX;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        startX = hookPoint.localPosition.x;
    }

    public void ResetCrane()
    {
        direction = 1f;
        hookPoint.localPosition = new Vector3(startX, hookPoint.localPosition.y, hookPoint.localPosition.z);
    }

    void Update()
    {
        if (GameManager.Instance.State != GameState.Playing)
            return;

        Vector3 local = hookPoint.localPosition;

        local.x += direction *
                   GameManager.Instance.Config.craneSpeed *
                   Time.deltaTime;

        hookPoint.localPosition = local;

        if (Mathf.Abs(local.x - startX) >
            GameManager.Instance.Config.craneRange)
        {
            direction *= -1f;
        }
    }
}
