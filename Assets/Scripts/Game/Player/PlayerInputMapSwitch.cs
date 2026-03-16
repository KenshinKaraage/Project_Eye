using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerInputMapSwitch : MonoBehaviour
{
    [SerializeField] private PlayerInput playerInput;
    public bool IsPushing { get; private set; }

    public void SwitchToPlayer()
    {
        playerInput.SwitchCurrentActionMap("Player");

        StartCoroutine(closeEnumerator());
    }

    public void SwitchToUI()
    {
        playerInput.SwitchCurrentActionMap("UI");

        StartCoroutine(closeEnumerator());
    }

    private IEnumerator closeEnumerator()
    {
        IsPushing = true;
        yield return new WaitWhile(() => ActionPushed());
        IsPushing = false;
    }

    private bool ActionPushed()
    {
        InputAction waitActionPlayer = playerInput.actions.FindActionMap("Player").FindAction("Search");
        InputAction waitActionUI = playerInput.actions.FindActionMap("UI").FindAction("Submit");

        return waitActionPlayer.ReadValue<float>() == 1f || waitActionUI.ReadValue<float>() == 1f;
    }
}
