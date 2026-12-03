using UnityEngine;
using UnityEngine.InputSystem;

public class MovementTest : MonoBehaviour
{
    private Rigidbody rb;
    private Vector2 moveInput;
    public float speed = 10;
    private bool isGrounded;
    private Vector3 input;
    private RaycastHit hit;
    public LayerMask groundLayer;
    private bool grounded;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void OnJump(InputAction.CallbackContext cn)
    {
        if (cn.performed)
        {
            rb.AddForce(0, -rb.linearVelocity.y, 0, ForceMode.VelocityChange);
            rb.AddForce(0, 5, 0, ForceMode.Impulse);
        }
    }

    public void OnMovement(InputAction.CallbackContext cn)
    {
        moveInput = cn.ReadValue<Vector2>();
    }
    private void FixedUpdate()
    {
        grounded = Physics.Raycast(transform.position, Vector3.down, out hit, 1.7f);
        input = new Vector3(moveInput.x * speed / 0.6f, 0f, moveInput.y * speed / 1f);

        if (grounded)
        {
            rb.linearDamping = 2f;
            if (hit.normal != Vector3.up)
            {
                rb.AddForce(0, 9.81f, 0);
            }
        }
        else
        {
            rb.linearDamping = 0;
        }
        input = Vector3.ProjectOnPlane(input, hit.normal);
        if (grounded)
        {
            rb.AddForce(input);
        }
        else
        {
            rb.AddForce(input * 0.4f);
        }
        
        LimitSpeed();
        Debug.Log(grounded);
    }
    private void LimitSpeed()
    {
        Vector3 horizVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (horizVel.magnitude > speed)
        {
            horizVel = horizVel.normalized * speed;
            rb.linearVelocity = new Vector3(horizVel.x, rb.linearVelocity.y, horizVel.z);
        }
    }
    private void DoGravity()
    {
        if (grounded)
        {
            rb.AddForce(new Vector3(0f, -9.81f, 0f));
        }
    }
}
    //return Vector3.Angle(Vector3.up, hit.normal) > 30f && Vector3.Angle(Vector3.up, hit.normal) != 0;