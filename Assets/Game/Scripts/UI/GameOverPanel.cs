using UnityEngine;
using TMPro;

public class GameOverPanel : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text heightText;

    public void Show(int score, int height)
    {
        gameObject.SetActive(true);
        scoreText.text = $"Score: {score}";
        heightText.text = $"Height: {height}";
    }

    public void OnRetry()
    {
        GameManager.Instance.StartGame();
    }
}
