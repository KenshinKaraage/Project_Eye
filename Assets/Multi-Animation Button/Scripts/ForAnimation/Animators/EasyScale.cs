using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class EasyScale : EasyTweenAnimation
{
    [SerializeField] Transform targetTransform;
    [SerializeField] Vector2 afterScale;
    [SerializeField] Ease animationEase;
    [SerializeField] float animationTime;

    public override void SetPlayed()
    {
        targetTransform.localScale = afterScale;
    }

    public override void Play()
    {
        currentTween = targetTransform.DOScale(afterScale, animationTime)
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
