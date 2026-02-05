using UnityEngine;

public class ComboSystem : Singleton<ComboSystem>
{
    public void Perfect()
    {
        GameManager.Instance.AddCombo();
        GameManager.Instance.AddScore(GameManager.Instance.Config.perfectBonus);

        Haptics.Light();
        CameraController.Instance.Shake();
    }

    public void Normal()
    {
        GameManager.Instance.ResetCombo();
        GameManager.Instance.AddScore(1);
        CameraController.Instance.Shake();
    }
}
