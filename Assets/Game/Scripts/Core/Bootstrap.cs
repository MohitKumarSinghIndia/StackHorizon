using UnityEngine;
using DG.Tweening;

public class Bootstrap : MonoBehaviour
{
    [SerializeField] private GameConfig config;

    void Awake()
    {
        Application.targetFrameRate = 120;
        QualitySettings.vSyncCount = 0;

        DOTween.Init(true, true, LogBehaviour.ErrorsOnly);
        DOTween.defaultRecyclable = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.Config = config;
        }
    }

    void Start()
    {
        GameManager.Instance.StartGame();
    }
}
