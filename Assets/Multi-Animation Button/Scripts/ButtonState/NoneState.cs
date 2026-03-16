using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoneState : IButtonState
{
    public ButtonMode Mode()
    {
        return ButtonMode.None;
    }

    public void OnEnter(ButtonStateContext context)
    {
        context.ChangeState(new HoverState());
    }

    public void OnExit(ButtonStateContext context)
    {}

    public void OnDown(ButtonStateContext context)
    {}

    public void OnUp(ButtonStateContext context)
    {}
}
