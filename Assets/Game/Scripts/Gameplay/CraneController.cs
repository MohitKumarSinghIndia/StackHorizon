using UnityEngine;
using DG.Tweening;

public class CraneController : Singleton<CraneController>
{
    public Transform hookPoint;

    float startX;
    float currentSpeed;
    Tween craneTween;

    void Start()
    {
        startX = hookPoint.localPosition.x;

        currentSpeed = GameManager.Instance.Config.craneSpeed;

        StartCrane();
    }

    public void StartCrane()
    {
        craneTween?.Kill();

        float range = GameManager.Instance.Config.craneRange;
        float moveTime = range / currentSpeed;

        Sequence seq = DOTween.Sequence();

        seq.Append(
            hookPoint.DOLocalMoveX(startX + range, moveTime)
                .SetEase(Ease.Linear)
        );

        seq.Append(
            hookPoint.DOLocalMoveX(startX, moveTime)
                .SetEase(Ease.Linear)
        );

        seq.Append(
            hookPoint.DOLocalMoveX(startX - range, moveTime)
                .SetEase(Ease.Linear)
        );

        seq.Append(
            hookPoint.DOLocalMoveX(startX, moveTime)
                .SetEase(Ease.Linear)
        );

        seq.SetLoops(-1);

        craneTween = seq;
    }

    public void IncreaseSpeed()
    {
        float increasePercent = GameManager.Instance.Config.craneSpeedIncreasePerBlock;
        float baseSpeed = GameManager.Instance.Config.craneSpeed;
        float maxMultiplier = GameManager.Instance.Config.maxCraneSpeedMultiplier;

        float maxSpeed = baseSpeed * maxMultiplier;

        currentSpeed *= (1f + increasePercent);

        currentSpeed = Mathf.Min(currentSpeed, maxSpeed);

        ResetCrane();
    }

    public void StopCrane()
    {
        craneTween?.Kill();
    }

    public void ResetCrane()
    {
        StopCrane();

        hookPoint.localPosition = new Vector3(
            startX,
            hookPoint.localPosition.y,
            hookPoint.localPosition.z
        );

        StartCrane();
    }
}
