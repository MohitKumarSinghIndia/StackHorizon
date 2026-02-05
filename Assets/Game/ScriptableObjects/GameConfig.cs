using UnityEngine;

[CreateAssetMenu(menuName = "StackHorizon/GameConfig")]
public class GameConfig : ScriptableObject
{
    [Header("Blocks")]
    public float blockWidth = 1f;
    public float blockHeight = 1f;
    public float blockForce = 20;

    [Header("Perfect")]
    public float perfectThreshold = 0.08f;
    public int perfectBonus = 2;

    [Header("Crane")]
    public float craneRange = 3.5f;
    public float craneSpeed = 2.5f;
    public float craneSpeedIncreasePerBlock = 0.15f;
    public float maxCraneSpeedMultiplier = 2.2f;

    [Header("Camera")]
    public float cameraSmooth = 0.25f;
    public float shakeStrength = 0.25f;

}
