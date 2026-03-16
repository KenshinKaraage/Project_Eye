using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoverState : IButtonState
{
    public ButtonMode Mode()
    {
        return ButtonMode.Hover;
    }

    public void OnEnter(ButtonStateContext context)
    {}

    public void OnExit(ButtonStateContext context)
    {
        context.ChangeState(new NoneState());
    }

    public void OnDown(ButtonStateContext context)
    {
        context.ChangeState(new PressedState());
    }

    public void OnUp(ButtonStateContext context)
    {}
}
