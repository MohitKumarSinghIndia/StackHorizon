using UnityEngine;

public class UIManager : Singleton<UIManager>
{
    public MenuPanel menuPanel;
    public HUDPanel hudPanel;
    public GameOverPanel gameOverPanel;

    public void ShowMenu()
    {
        menuPanel.gameObject.SetActive(true);
        hudPanel.gameObject.SetActive(false);
        gameOverPanel.gameObject.SetActive(false);
    }

    public void ShowHUD()
    {
        hudPanel.gameObject.SetActive(true);
        gameOverPanel.gameObject.SetActive(false);
        menuPanel.gameObject.SetActive(false);
    }

    public void ShowGameOver(int score, int height)
    {
        hudPanel.gameObject.SetActive(false);
        menuPanel.gameObject.SetActive(false);
        gameOverPanel.Show(score, height);
    }

    public void UpdateScore(int value) => hudPanel.SetScore(value);
    public void UpdateCombo(int value) => hudPanel.SetCombo(value);
    public void UpdateHeight(int value) => hudPanel.SetHeight(value);
}
