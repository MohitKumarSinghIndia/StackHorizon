using UnityEngine;

public class PlacementEvaluator : MonoBehaviour
{
    public bool Evaluate(Block current, Block previous)
    {
        float prevMin = previous.transform.position.x - previous.Width / 2f;
        float prevMax = previous.transform.position.x + previous.Width / 2f;

        float currMin = current.transform.position.x - current.Width / 2f;
        float currMax = current.transform.position.x + current.Width / 2f;

        float overlap = Mathf.Min(prevMax, currMax) - Mathf.Max(prevMin, currMin);

        if (overlap <= 0f)
            return false;

        float diff = Mathf.Abs(
            current.transform.position.x - previous.transform.position.x
        );

        if (diff <= GameManager.Instance.Config.perfectThreshold)
        {
            current.transform.position = new Vector3(
                previous.transform.position.x,
                current.transform.position.y,
                current.transform.position.z
            );

            ComboSystem.Instance.Perfect();
        }
        else
        {
            float dir = current.transform.position.x >
                        previous.transform.position.x ? 1f : -1f;

            float offset = (current.Width - overlap) / 2f * dir;
            current.Trim(overlap, -offset);

            ComboSystem.Instance.Normal();
        }

        return true;
    }
}
