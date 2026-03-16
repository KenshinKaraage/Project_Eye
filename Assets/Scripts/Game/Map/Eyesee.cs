using UnityEngine;
using System;

public class Eyesee : MonoBehaviour
{
    public bool isSet { get; private set; }

    private Action<bool> setAction;
    public void AddSetAction(Action<bool> action)
    {
        setAction += action;
        action(isSet);
    }

    public void Set(bool isSet)
    {
        this.isSet = isSet;
        if (setAction != null) setAction(isSet);
    }
}
