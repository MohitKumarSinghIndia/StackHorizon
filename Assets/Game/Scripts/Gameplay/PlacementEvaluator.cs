using UnityEngine;

public class PlacementEvaluator : MonoBehaviour
{
    public bool Evaluate(Block current, Block previous)
    {
        // First block always valid
        if (previous == null)
            return true;

        // Previous block X bounds
        float prevMin = previous.transform.position.x - previous.Width * 0.5f;
        float prevMax = previous.transform.position.x + previous.Width * 0.5f;

        // Current block X bounds
        float currMin = current.transform.position.x - current.Width * 0.5f;
        float currMax = current.transform.position.x + current.Width * 0.5f;

        // Calculate horizontal overlap
        float overlap = Mathf.Min(prevMax, currMax) -
                        Mathf.Max(prevMin, currMin);

        if (overlap <= 0f)
            return false;

        float diff = Mathf.Abs(
            current.transform.position.x - previous.transform.position.x
        );

        if (diff <= GameManager.Instance.Config.perfectThreshold)
            ComboSystem.Instance.Perfect();
        else
            ComboSystem.Instance.Normal();

        return true;
    }
}
