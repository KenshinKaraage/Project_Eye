using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class EasyFade : EasyTweenAnimation
{
    [SerializeField] CanvasGroup targetCanvasGroup;
    [SerializeField] float afterAlpha;
    [SerializeField] Ease animationEase;
    [SerializeField] float animationTime;

    public override void SetPlayed()
    {
        targetCanvasGroup.alpha = afterAlpha;
    }

    public override void Play()
    {
        currentTween = targetCanvasGroup.DOFade(afterAlpha, animationTime)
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
