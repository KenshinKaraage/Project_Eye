using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float moveSpeed = 10f;
    private Vector3 currentVelocity;
    private float lerpT = 0.5f;
    private Vector2 currentInput;

    private void Update()
    {
        Vector3 moveDir = rb.transform.right * currentInput.x + rb.transform.forward * currentInput.y;

        rb.linearVelocity = Vector3.Slerp(rb.linearVelocity, currentVelocity, lerpT);

        currentVelocity = moveDir * moveSpeed;
    }

    public void OnNavigate(InputAction.CallbackContext context)
    {
        currentInput = context.ReadValue<Vector2>();
    }
}
