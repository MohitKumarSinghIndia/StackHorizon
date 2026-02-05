using UnityEngine;
using UnityEngine.InputSystem;

public class BlockSpawner : MonoBehaviour
{
    public static BlockSpawner Instance;

    public Transform hookPoint;
    public PlacementEvaluator evaluator;

    Block current;
    Block last;

    int allowDropAfterFrame = -1;

    void Awake()
    {
        Instance = this;
    }

    public void StartSpawning()
    {
        current = null;
        last = null;

        SpawnMovingBlock();

        allowDropAfterFrame = Time.frameCount + 1;
    }

    void Update()
    {
        if (GameManager.Instance.State != GameState.Playing)
            return;

        if (Time.frameCount < allowDropAfterFrame)
            return;

        bool tap =
            (Touchscreen.current != null &&
             Touchscreen.current.primaryTouch.press.wasPressedThisFrame) ||
            (Mouse.current != null &&
             Mouse.current.leftButton.wasPressedThisFrame);

        if (tap && current != null)
            current.Drop();
    }

    void SpawnMovingBlock()
    {
        current = BlockPool.Instance.Get();
        current.Initialize(GameManager.Instance.Config.blockWidth);
        current.AttachToHook(hookPoint);

        allowDropAfterFrame = Time.frameCount + 1;
    }

    public void OnBlockLanded(Block landed)
    {
        bool success = last == null || evaluator.Evaluate(landed, last);

        if (!success)
        {
            GameManager.Instance.GameOver();
            return;
        }

        GameManager.Instance.AddHeight();

        if (GameManager.Instance.Height % 2 == 0)
        {
            CraneController.Instance.IncreaseSpeed();
        }

        last = landed;

        SpawnMovingBlock();
    }

    public void ResetSpawner()
    {
        current = null;
        last = null;
    }
}
