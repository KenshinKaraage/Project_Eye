using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PressedState : IButtonState
{
    public ButtonMode Mode()
    {
        return ButtonMode.Pressed;
    }

    public void OnEnter(ButtonStateContext context)
    {}

    public void OnExit(ButtonStateContext context)
    {
        context.ChangeState(new NoneState());
    }

    public void OnDown(ButtonStateContext context)
    {}

    public void OnUp(ButtonStateContext context)
    {
        context.ChangeState(new SelectedState());
    }
}
