using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerController : MonoBehaviour
{
    public float speed = 6f;
    public float jumpHeight = 4.5f;

    public float acceleration = 30f;
    private float gravity = -9.82f;
    public float gravityFallBust = 8f;
    public float vertical = 0;

    public float coyoteTimeValue = 0.2f;
    public float counterCoyoteTime;

    public float jumpBufferValue = 0.15f;
    private float jumpBufferCounter;

    public int jumpCounter = 0;
    public int maxJumps = 2;
    public bool doubleJumpKey = true;
    public float jumpMultiplier = 0.8f;
    public bool hasJump = false;

    private CharacterController cc;
    private Vector2 inputVector;//almacena las variable x,y del wasd o joystick
    private Vector2 targetSpeed;
    private Vector2 currentSpeed;
    private Vector2 velocity;
    private Vector3 handleVelocity;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        HorizontalMovement();
        VerticalMovement();
        HandleMovement();
        HandleRotation();
    }

    public void HorizontalMovement()
    {
        targetSpeed = new Vector2(inputVector.y,  -inputVector.x) * speed;
        currentSpeed = new Vector2(velocity.x,  velocity.y);

        currentSpeed = Vector2.MoveTowards(currentSpeed,targetSpeed,acceleration * Time.deltaTime);

        velocity.x = currentSpeed.x;
        velocity.y = currentSpeed.y;
    }
    public void VerticalMovement()
    {
        //CoyoteTime + jumpBuffer
        if (cc.isGrounded)
        {
            counterCoyoteTime = coyoteTimeValue;

            if (vertical < 0)//asegurar el isGrounded
            {
                vertical = -1f;
                jumpCounter = 0;
                hasJump = false;
            }
        }
        else
        {
            counterCoyoteTime -= Time.deltaTime;
            jumpBufferCounter -= Time.deltaTime;
        }
        //Salto
        if (jumpBufferCounter > 0 && counterCoyoteTime > 0)
        {
            Jump(1);
            jumpBufferCounter = 0;
            counterCoyoteTime = 0;
            hasJump = true;
        }
        if (jumpCounter < maxJumps && jumpBufferCounter > 0 && doubleJumpKey && hasJump)
        {
            Jump(jumpMultiplier);
            jumpCounter++;
        }
        //Gravity
        if (vertical < 0)//buffer de caida
        {
            vertical += gravity * gravityFallBust * Time.deltaTime;
        }
        else vertical += gravity * Time.deltaTime;
    }

    public void HandleMovement()
    {
        handleVelocity = new Vector3(velocity.x, vertical, velocity.y);
        cc.Move(handleVelocity * Time.deltaTime);
    }
    void HandleRotation()
    {
        Vector3 moveDir = new Vector3(inputVector.x, 0, inputVector.y);

        if (moveDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 12f * Time.deltaTime);
        }
    }

    public void Jump(float jumpMultipier)
    {
        vertical = Mathf.Sqrt(jumpHeight * gravity/2 * -2) * jumpMultipier;
    }

    //Funcion callback que asigna valor a inputVector( Vector2 )
    public void OnMove(InputValue inputValue)
    {
        inputVector = inputValue.Get<Vector2>();
    }
    public void OnJump(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            jumpBufferCounter = jumpBufferValue;
        }
    }
}