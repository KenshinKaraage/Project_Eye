using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ButtonEventPlayer : MonoBehaviour
{
    ButtonStateContext context;
    [SerializeField] List<ButtonEventCollecter> buttonEventCollecterList;

    private void Awake()
    {
        context = GetComponent<ButtonStateContext>();
        context.AddStateChangeEvent(OnStateChanged);
    }

    private void OnStateChanged(ButtonMode mode)
    {
        foreach (ButtonEventCollecter eventCollecter in buttonEventCollecterList)
        {
            if (eventCollecter.EventMode == mode)
            {
                eventCollecter.Play();
            }
        }
    }

    public void AddEvent(ButtonMode mode, UnityAction unityAction)
    {
        foreach (ButtonEventCollecter eventCollecter in buttonEventCollecterList)
        {
            if (eventCollecter.EventMode == mode)
            {
                Debug.Log("add");
                eventCollecter.AddEvent(unityAction);
            }
        }
    }
}
