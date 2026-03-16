using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public abstract class EasyTweenAnimation : MonoBehaviour
{
    [SerializeField] bool isLoop;
    [SerializeField] protected LoopType loopType;
    protected int loopTime;
    [SerializeField] protected float delay;
    public bool IsLoop { private set; get; }

    protected Tween currentTween;


    protected void Awake()
    {
        loopTime = isLoop ? -1 : 0;
        IsLoop = isLoop;
    }

    public abstract void Play();

    public abstract void Stop();


    public abstract void SetPlayed();
}
