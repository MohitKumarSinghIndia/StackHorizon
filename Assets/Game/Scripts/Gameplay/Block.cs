using UnityEngine;

public class Block : MonoBehaviour
{
    public float Width { get; private set; }

    public void Initialize(float width, Vector3 position)
    {
        Width = width;
        transform.position = position;
        transform.localScale = new Vector3(width, 1f, 1f);
    }

    public void Trim(float newWidth, float offsetX)
    {
        Width = newWidth;
        transform.localScale = new Vector3(newWidth, 1f, 1f);
        transform.position += Vector3.right * offsetX;
    }
}
