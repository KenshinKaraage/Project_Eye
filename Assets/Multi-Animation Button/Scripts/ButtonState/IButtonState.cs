using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IButtonState
{
    ButtonMode Mode();
    void OnEnter(ButtonStateContext context);
    void OnExit(ButtonStateContext context);
    void OnDown(ButtonStateContext context);
    void OnUp(ButtonStateContext context);
}
