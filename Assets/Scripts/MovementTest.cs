using UnityEngine;
using UnityEngine.InputSystem;

public class MovementTest : MonoBehaviour
{
    private Rigidbody rb;
    private Vector2 move;
    public float speed = 4;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void OnJump(InputAction.CallbackContext cn)
    {
        if (cn.performed)
        {
            rb.AddForce(0, 10, 0,ForceMode.Impulse);
        }
        
    }
    
    public void OnMovement(InputAction.CallbackContext cn)
    {
        move = cn.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        rb.AddForce(move.x*speed, 0, move.y*speed);
    }
}
