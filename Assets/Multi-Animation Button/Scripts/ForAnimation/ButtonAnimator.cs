using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ButtonAnimator : MonoBehaviour
{
    [SerializeField] ButtonMode animationMode;
    public ButtonMode AnimationMode { private set; get; }
    List<EasyTweenAnimation> animationList;

    private void Awake()
    {
        AnimationMode = animationMode;
        animationList = GetComponents<EasyTweenAnimation>().ToList();

        if (animationMode == ButtonMode.None)
        {
            foreach (EasyTweenAnimation animation in animationList)
            {
                animation.SetPlayed();
            }
        }
    }

    public void Play()
    {
        foreach (EasyTweenAnimation animation in animationList)
        {
            animation.Play();
        }
    }

    public void Stop()
    {
        foreach (EasyTweenAnimation animation in animationList)
        {
            if (animation.IsLoop)
            {
                animation.Stop();
            }
        }
    }
}
