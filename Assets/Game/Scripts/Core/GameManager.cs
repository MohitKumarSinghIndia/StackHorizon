using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [Header("Config")]
    public GameConfig Config;

    public GameState State { get; private set; }

    public int Score { get; private set; }
    public int Combo { get; private set; }
    public int Height { get; private set; }

    public void SetState(GameState state)
    {
        State = state;
        Debug.Log("Game State -> " + state);
    }

    public void StartGame()
    {
        Score = 0;
        Combo = 0;
        Height = 0;

        BlockPool.Instance.ClearAll();
        BlockSpawner.Instance.ResetSpawner();
        CraneController.Instance.ResetCrane();

        ResetUI();
        SetState(GameState.Playing);

        UIManager.Instance.ShowHUD();
        BlockSpawner.Instance.StartSpawning();
    }

    public void AddScore(int value)
    {
        Score += value;
        UIManager.Instance.UpdateScore(Score);
    }
    public void ResetScore()
    {
        Score = 0;
        UIManager.Instance.UpdateScore(Score);
    }

    public void AddCombo()
    {
        Combo++;
        UIManager.Instance.UpdateCombo(Combo);
    }

    public void ResetCombo()
    {
        Combo = 0;
        UIManager.Instance.UpdateCombo(Combo);
    }

    public void AddHeight()
    {
        Height++;
        UIManager.Instance.UpdateHeight(Height);
    }

    public void ResetHeight()
    {
        Height = 0;
        UIManager.Instance.UpdateHeight(Height);
    }

    public void GameOver()
    {
        SetState(GameState.GameOver);
        UIManager.Instance.ShowGameOver(Score, Height);
    }

    public void ResetUI()
    {
        ResetScore();
        ResetHeight();
        ResetCombo();
    }
}
