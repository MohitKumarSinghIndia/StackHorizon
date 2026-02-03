using UnityEngine;

public class CraneController : MonoBehaviour
{
    float direction = 1f;
    float startX;

    void Start()
    {
        startX = transform.position.x;
    }

    void Update()
    {
        if (GameManager.Instance.State != GameState.Playing)
            return;

        transform.Translate(
            Vector3.right *
            direction *
            GameManager.Instance.Config.craneSpeed *
            Time.deltaTime
        );

        if (Mathf.Abs(transform.position.x - startX) >
            GameManager.Instance.Config.craneRange)
        {
            direction *= -1f;
        }
    }
}
