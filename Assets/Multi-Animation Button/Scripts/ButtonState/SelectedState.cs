using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectedState : IButtonState
{
    public ButtonMode Mode()
    {
        return ButtonMode.Selected;
    }

    public void OnDown(ButtonStateContext context)
    {}

    public void OnEnter(ButtonStateContext context)
    {}

    public void OnExit(ButtonStateContext context)
    {}

    public void OnUp(ButtonStateContext context)
    {}
}
