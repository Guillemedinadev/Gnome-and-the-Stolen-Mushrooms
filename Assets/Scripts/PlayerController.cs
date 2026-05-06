using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerController : MonoBehaviour
{
    public float speed = 8f;
    public float jumpHeight = 5f;
    public float acceleration = 25f;
    private float gravity = -9.82f;
    public float gravityBuster = 3f;
    private bool jumpRequest = false;
    public float vertical = 0;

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
        if (cc.isGrounded)
        {
            if (jumpRequest)
            {
                vertical = Mathf.Sqrt(jumpHeight * gravity * -2);
                jumpRequest = false;
            }
            else if (vertical <= 0)
            {
                vertical = -1f;
            }
        }
        else
        {
            vertical += gravity * Time.deltaTime;
        }
    }

    public void HandleMovement()
    {
        handleVelocity = new Vector3(velocity.x, vertical, velocity.y);
        cc.Move(handleVelocity * Time.deltaTime);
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
            jumpRequest = true;
        }
    }
}