using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ButtonEventCollecter : MonoBehaviour
{
    [SerializeField] ButtonMode eventMode;
    public ButtonMode EventMode { private set; get; }
    [SerializeField] UnityEvent playEvent;

    private void Start()
    {
        EventMode = eventMode;
    }

    public void Play()
    {
        playEvent.Invoke();
    }

    public void AddEvent(UnityAction unityAction)
    {
        playEvent.AddListener(unityAction);
    }
}
