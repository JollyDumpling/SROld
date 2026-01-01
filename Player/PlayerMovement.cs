using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float crouchSpeed = 2f;
    public float sensitivity = 2f;

    public float jumpForce = 5f;
    public float gravity = 30f;
    public float airControl = 0.2f;

    public float dashDistance = 5f;
    public float dashCooldown = 2f;

    public float knockbackForce = 10f;

    private CharacterController characterController;
    private Vector3 moveDirection;
    private bool isGrounded;
    private bool isCrouching;
    private bool canDash = true;

    private float rotationX = 0f;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMovementInput();
        HandleMouseLook();
        HandleJump();
        HandleCrouch();
        ApplyGravity();
        HandleDashInput();
    }

void HandleMovementInput()
{
    float moveSpeed = isCrouching ? crouchSpeed : (Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed);

    float horizontal = Input.GetAxis("Horizontal");
    float vertical = Input.GetAxis("Vertical");

    Vector3 moveInput = new Vector3(horizontal, 0f, vertical);
    moveInput.Normalize();

    Vector3 forward = transform.TransformDirection(Vector3.forward);
    Vector3 right = transform.TransformDirection(Vector3.right);

    Vector3 desiredMoveDirection = (forward * moveInput.z) + (right * moveInput.x);
    moveDirection = Vector3.Lerp(moveDirection, desiredMoveDirection.normalized * moveSpeed, Time.deltaTime * 20f); // Adjust the multiplier for quicker stops

    // Apply movement to the CharacterController
    characterController.Move(moveDirection * Time.deltaTime);

    // Check if the player is grounded
    isGrounded = characterController.isGrounded;

    // If grounded, zero out the y component of moveDirection
    if (isGrounded)
    {
        moveDirection.y = 0f;
    }

    Debug.Log("Is Grounded: " + isGrounded);
}




    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        rotationX -= Input.GetAxis("Mouse Y") * sensitivity;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f);

        // Apply rotation to the camera instead of the entire player object
        Camera.main.transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        transform.rotation *= Quaternion.Euler(0f, mouseX, 0f);
    }


    void HandleJump()
{
    if (Input.GetButtonDown("Jump"))
    {
        Debug.Log("Jump button pressed");
        if (isGrounded)
        {
            moveDirection.y = jumpForce;
            Debug.Log("Jumping");
        }
    }
}



    void HandleCrouch()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            isCrouching = !isCrouching;
            characterController.height = isCrouching ? 0.5f : 2f;
        }
    }

    void ApplyGravity()
    {
        if (!isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }
    }

    void HandleDashInput()
    {
        if (canDash)
        {
            float dashInputX = Input.GetAxis("Horizontal");
            float dashInputY = Input.GetAxis("Vertical");

            if (Input.GetKeyDown(KeyCode.LeftShift) && (dashInputX != 0 || dashInputY != 0))
            {
                Vector3 dashDirection = new Vector3(dashInputX, 0f, dashInputY).normalized;
                Dash(dashDirection);
                canDash = false;
                Invoke("ResetDash", dashCooldown);
            }
        }
    }

    void Dash(Vector3 direction)
    {
        // Implement dash logic here
        float dashDistanceAdjusted = dashDistance;

        // Check for obstacles and adjust dash distance if needed

        moveDirection = direction * dashDistanceAdjusted;
    }

    void ResetDash()
    {
        canDash = true;
    }

    public void ApplyKnockback(Vector3 direction)
    {
        // Implement knockback logic here
        moveDirection = direction * -knockbackForce;
    }
}
