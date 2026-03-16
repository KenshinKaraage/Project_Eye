using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class EasyColor : EasyTweenAnimation
{
    [SerializeField] Image targetImage;
    [SerializeField] Color afterColor = Color.white;
    [SerializeField] Ease animationEase;
    [SerializeField] float animationTime;

    public override void SetPlayed()
    {
        targetImage.color = afterColor;
    }

    public override void Play()
    {
        currentTween = targetImage.DOColor(afterColor, animationTime)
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
