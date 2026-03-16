using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class EasyRotate : EasyTweenAnimation
{
    [SerializeField] Transform targetTransform;
    [SerializeField] float afterDegree;
    [SerializeField] Ease animationEase;
    [SerializeField] float animationTime;
    [SerializeField] bool isAfter;

    float afterRotation;

    private new void Awake()
    {
        if (isAfter)
        {
            afterRotation = targetTransform.localEulerAngles.z;
        }
        else
        {
            afterRotation = targetTransform.localEulerAngles.z + afterDegree;
        }

        base.Awake();
    }

    public override void SetPlayed()
    {
        targetTransform.localEulerAngles = new Vector3(0, 0, afterRotation);
    }

    public override void Play()
    {
        currentTween = targetTransform.DOLocalRotate(new Vector3(0, 0, afterRotation), animationTime)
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
