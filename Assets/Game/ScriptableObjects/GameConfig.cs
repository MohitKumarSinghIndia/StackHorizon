using UnityEngine;

[CreateAssetMenu(menuName = "TowerRush/GameConfig")]
public class GameConfig : ScriptableObject
{
    [Header("Blocks")]
    public float initialBlockWidth = 3f;
    public float minBlockWidth = 0.5f;

    [Header("Perfect")]
    public float perfectThreshold = 0.08f;
    public int perfectBonus = 2;

    [Header("Crane")]
    public float craneSpeed = 3f;
    public float craneRange = 3.5f;

    [Header("Camera")]
    public float cameraYOffset = 4f;
    public float cameraSmooth = 0.25f;
    public float shakeStrength = 0.12f;
}
