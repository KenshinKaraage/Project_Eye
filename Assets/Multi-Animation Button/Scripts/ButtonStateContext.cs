using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public enum ButtonMode
{
    None,
    Hover,
    Pressed,
    Selected,
}

public class ButtonStateContext : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    IButtonState currentButtonState;

    Action<ButtonMode> OnStateChanged;

    public bool IsChangable { private set; get; }

    private void Awake()
    {
        currentButtonState = new NoneState();
        IsChangable = true;
    }

    public void SetChangable(bool isChangable)
    {
        this.IsChangable = isChangable;
        if (!isChangable)
        {
            ResetState();
        }
    }

    public void AddStateChangeEvent(Action<ButtonMode> action)
    {
        OnStateChanged += action;
    }

    public void ChangeState(IButtonState state)
    {
        if (!IsChangable) return;
      
        currentButtonState = state;
        OnStateChanged(state.Mode());
    }

    public void ResetState()
    {
        ChangeState(new NoneState());
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        currentButtonState.OnEnter(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        currentButtonState.OnExit(this);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        currentButtonState.OnDown(this);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        currentButtonState.OnUp(this);
    }
}
