using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce=5f;

    private Rigidbody rb;
    private Vector2 inputVector;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }


    void FixedUpdate()
    {
        Move();
    }

    public void Move()
    {
        Vector3 velocity = rb.linearVelocity;

        velocity.x = Mathf.Lerp(velocity.x, inputVector.y * speed, 10f * Time.fixedDeltaTime);
        velocity.z = Mathf.Lerp(velocity.z, -inputVector.x * speed, 10f * Time.fixedDeltaTime);

        rb.linearVelocity = velocity;
    }
    /*public void Jump()
    {
        rb.linearVelocity = new Vector3(
            rb.linearVelocity.x,
            jumpForce,
            rb.linearVelocity.z
        );
    }*/

    //Input
    public void OnMove(InputValue inputValue)
    {
        inputVector = inputValue.Get<Vector2>();
    }

    /*public void OnJump(InputValue inputValue)
    {
        if(inputValue.isPressed)
        {
            Jump();
        }
    }*/
}
