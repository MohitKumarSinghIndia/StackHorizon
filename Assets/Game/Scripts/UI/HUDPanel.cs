using UnityEngine;
using TMPro;

public class HUDPanel : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text comboText;
    public TMP_Text heightText;

    public void SetScore(int value)
    {
        scoreText.text = $"Score: {value}";
    }

    public void SetCombo(int value)
    {
        comboText.text = value > 0 ? $"Combo x{value}" : "";
    }

    public void SetHeight(int value)
    {
        heightText.text = $"Height: {value}";
    }
}
