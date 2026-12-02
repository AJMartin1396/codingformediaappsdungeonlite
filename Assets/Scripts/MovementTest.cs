using UnityEngine;
using UnityEngine.InputSystem;

public class MovementTest : MonoBehaviour
{
    private Rigidbody rb;
    private Vector2 moveInput;
    public float speed = 10;
    public float maxSpeed = 4;
    private Vector3 playerMovement;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void OnJump(InputAction.CallbackContext cn)
    {
        if (cn.performed)
        {   
            rb.AddForce(0,-rb.linearVelocity.y,0,ForceMode.VelocityChange);
            rb.AddForce(0, 5, 0,ForceMode.Impulse);
        }
    }
    
    public void OnMovement(InputAction.CallbackContext cn)
    {
        moveInput = cn.ReadValue<Vector2>();
    }
    private void FixedUpdate()
    {
        rb.AddForce(moveInput.x*speed/0.6f, 0f, moveInput.y*speed/0.6f);
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 1.2f) && Vector3.Angle(Vector3.down,hit.normal)>30f)
        {
            rb.linearDamping = 5;
            if (hit.normal != Vector3.up)
            {
                rb.AddForce(0,9.81f,0);
            }
        }
        else
        {
            rb.linearDamping = 0;
        }
        Debug.Log(Physics.Raycast(transform.position, Vector3.down, out hit, 0.5f));
    }  
}
