//#define MOUSEDELTA
#define MOUSEPOSITION

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRotation : MonoBehaviour
{
    [SerializeField] private Rigidbody playerRB;
    [SerializeField] private Transform cameraTransform;

    [SerializeField] private float basePlayerSensitivity = 100f;
    [SerializeField] private float baseCameraSensitivity = 25f;
    private float playerSensitivity;
    private float cameraSensitiivity;


    private float currentPlayerRotation;
    private float currentCameraRotation;
    private float lerpT = 0.5f;

    private void Update()
    {
        playerRB.rotation = Quaternion.Euler(0,Mathf.LerpAngle(playerRB.rotation.eulerAngles.y, currentPlayerRotation, lerpT), 0);
        cameraTransform.localRotation = Quaternion.Euler(Mathf.LerpAngle(cameraTransform.localEulerAngles.x, currentCameraRotation, lerpT), 0, 0);
    }


    public void OnLook(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Canceled) return;
        Vector2 input = context.ReadValue<Vector2>();

#if MOUSEDELTA
        currentPlayerRotation = currentPlayerRotation + input.x * playerSensitivity;
        currentCameraRotation = currentCameraRotation + input.y * -cameraSensitivity;
#endif
#if MOUSEPOSITION
        Vector2 lookPos = input;
        Vector2 mousePos = input - new Vector2(Screen.width, Screen.height) / 2;
        lookPos = new Vector2(mousePos.x / (Screen.width / 2), mousePos.y / (Screen.height / 2));
        currentPlayerRotation = lookPos.x * playerSensitivity;
        currentCameraRotation = lookPos.y * -cameraSensitiivity;
#endif

    }

    public void ChangeSensitivity(float x)
    {
        Debug.Log("sensitivity :" + x);
        playerSensitivity = basePlayerSensitivity * x;
        cameraSensitiivity = baseCameraSensitivity * x;
    }
}
