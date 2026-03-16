using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class EasyRectTransformDelta : EasyTweenAnimation
{
    [SerializeField] RectTransform targetRectTransform;
    [SerializeField] Vector2 afterDeltaXY;
    [SerializeField] Ease animationEase;
    [SerializeField] float animationTime;

    public override void SetPlayed()
    {
        targetRectTransform.sizeDelta = afterDeltaXY;
    }

    public override void Play()
    {
        currentTween = DOTween.To(()=> targetRectTransform.sizeDelta, (x)=> { targetRectTransform.sizeDelta = x; },afterDeltaXY, animationTime)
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
