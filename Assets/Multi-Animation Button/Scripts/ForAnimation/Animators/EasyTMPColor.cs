using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
public class EasyTMPColor : EasyTweenAnimation
{
    [SerializeField] TMP_Text targetText;
    [SerializeField] Color afterColor = Color.white;
    [SerializeField] Ease animationEase;
    [SerializeField] float animationTime;

    public override void SetPlayed()
    {
        targetText.color = afterColor;
    }

    public override void Play()
    {
        currentTween = targetText.DOColor(afterColor, animationTime)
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
