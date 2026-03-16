using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAct : MonoBehaviour
{
    [SerializeField] private PlayerSearchSensor playerSearchSensor;
    [SerializeField] private PlayerInputMapSwitch playerInputMapSwitch;

    private ItemTrigger currentItem;

    public void OnSearch(InputAction.CallbackContext context)
    {
        if (context.phase != InputActionPhase.Started || playerInputMapSwitch.IsPushing) return;

        if (playerSearchSensor.CurrentItem != null)
        {
            currentItem = playerSearchSensor.CurrentItem;

            playerSearchSensor.CurrentItem.SearchAction();
        }
    }

    public void OnSubmit(InputAction.CallbackContext context)
    {
        if (context.phase != InputActionPhase.Started || playerInputMapSwitch.IsPushing) return;

        if (currentItem != null)
        {
            currentItem.SubmitAction();
        }
    }

    public void OnCancel(InputAction.CallbackContext context)
    {
        if (context.phase != InputActionPhase.Started) return;

        if (currentItem != null)
        {
            currentItem.CancelAction();
        }
    }
}
