using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonAnimationPlayer : MonoBehaviour
{
    ButtonStateContext context;
    [SerializeField] List<ButtonAnimator> animatorList;

    private void Awake()
    {
        context = GetComponent<ButtonStateContext>();
        context.AddStateChangeEvent(OnStateChanged);
    }

    private void OnStateChanged(ButtonMode mode)
    {
        foreach (ButtonAnimator animator in animatorList)
        {
            if (animator.AnimationMode == mode)
            {
                animator.Play();
            }
            else
            {
                animator.Stop();
            }
        }
    }
}
