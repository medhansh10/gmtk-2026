using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float crouchSpeed = 2.5f;
    [SerializeField] private float acceleration = 10f;

    [Header("Jump & Gravity")]
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float jumpHeight = 1.3f;

    [Header("Crouch")]
    [SerializeField] private float crouchHeight = 1f;
    [SerializeField] private float crouchTransitionSpeed = 8f;

    [Header("Camera")]
    [SerializeField] private Transform cameraHolder;
    [SerializeField] private float crouchingCameraY = 0.3f;

    private CharacterController controller;

    private Vector2 moveInput;

    private Vector3 velocity;
    private Vector3 currentVelocity;

    private bool sprint;
    private bool isCrouching;

    private float standingHeight;
    private float standingCameraY;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        standingHeight = controller.height;
        if (cameraHolder != null)
            standingCameraY = cameraHolder.localPosition.y;
    }

    void Update()
    {
        GroundCheck();
        Move();
        ApplyGravity();
        HandleCrouch();
    }

    #region Input
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnSprint(InputValue value)
    {
        sprint = value.isPressed;
    }

    public void OnJump(InputValue value)
    {
        if (!value.isPressed)
            return;

        if (controller.isGrounded && !isCrouching)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    public void OnCrouch(InputValue value)
    {
        if (!value.isPressed)
            return;
        isCrouching = !isCrouching;
    }

    #endregion

    void GroundCheck()
    {
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
    }

    void Move()
    {
        float currentSpeed = walkSpeed;
        if (isCrouching)
        {
            currentSpeed = crouchSpeed;
        }
        else if (sprint)
        {
            currentSpeed = sprintSpeed;
        }

        Vector3 targetMove = transform.right * moveInput.x +transform.forward * moveInput.y;
        targetMove *= currentSpeed;

        currentVelocity = Vector3.Lerp(currentVelocity,targetMove,acceleration * Time.deltaTime);

        controller.Move(currentVelocity * Time.deltaTime);
    }

    void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void HandleCrouch()
    {
        float targetHeight = isCrouching ? crouchHeight : standingHeight;

        controller.height = Mathf.Lerp(controller.height,targetHeight,crouchTransitionSpeed * Time.deltaTime);

        controller.center = new Vector3(0,controller.height / 2f,0);

        if (cameraHolder != null)
        {
            float targetCameraY = isCrouching? crouchingCameraY: standingCameraY;
            Vector3 camPos = cameraHolder.localPosition;

            camPos.y = Mathf.Lerp(camPos.y,targetCameraY,crouchTransitionSpeed * Time.deltaTime);
            cameraHolder.localPosition = camPos;
        }
    }
}