using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class EasyMove : EasyTweenAnimation
{
    [SerializeField] Transform targetTransform;
    [SerializeField] Vector2 moveDistance;
    [SerializeField] Ease animationEase;
    [SerializeField] float animationTime;
    [SerializeField] bool isAfter;

    Vector2 afterPosition;

    private new void Awake()
    {
        if (isAfter)
        {
            afterPosition = targetTransform.localPosition;
        }
        else
        {
            afterPosition = (Vector2)targetTransform.localPosition + moveDistance;
        }

        base.Awake();
    }

    public override void SetPlayed()
    {
        targetTransform.localPosition = afterPosition;
    }

    public override void Play()
    {
        currentTween = targetTransform.DOLocalMove(afterPosition, animationTime)
                       .SetDelay(delay)
                       .SetLoops(loopTime, loopType)
                       .SetEase(animationEase)
                       .SetLink(this.gameObject)
                       .SetUpdate(true);
    }

    public override void Stop()
    {
        currentTween.Kill();
    }
}
