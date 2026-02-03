using UnityEngine;
using UnityEngine.InputSystem;

public class BlockSpawner : MonoBehaviour
{
    public Transform spawnPoint;
    public PlacementEvaluator evaluator;

    Block current;
    Block last;

    void Start()
    {
        SpawnBaseBlock();
        SpawnNextBlock();
    }

    void Update()
    {
        if (GameManager.Instance.State != GameState.Playing)
            return;

        // Mobile touch input
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            DropBlock();
        }

        // Mouse input (Editor / PC)
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            DropBlock();
        }
    }

    void SpawnBaseBlock()
    {
        last = BlockPool.Instance.Get();
        last.Initialize(
            GameManager.Instance.Config.initialBlockWidth,
            Vector3.zero
        );
    }

    void SpawnNextBlock()
    {
        current = BlockPool.Instance.Get();
        current.Initialize(last.Width, spawnPoint.position);
    }

    void DropBlock()
    {
        bool success = evaluator.Evaluate(current, last);

        if (!success)
        {
            GameManager.Instance.GameOver();
            return;
        }

        GameManager.Instance.IncreaseHeight();
        last = current;
        SpawnNextBlock();
    }
}
