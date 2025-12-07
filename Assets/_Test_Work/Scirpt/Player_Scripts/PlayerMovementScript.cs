using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovementScript : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float rotationSmoothTime = 0.12f;

    private CharacterController characterController;

    // Replace "PlayerControls" with whatever your Input Action Asset is named!
    [SerializeField] private Input_Action actions;  // This is the generated C# class

    // Input
    private Vector2 moveInput;
    private float velocity; // For SmoothDamp rotation (optional but smoother)

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        // Create instance of your input actions
        actions = new Input_Action();
    }

    private void OnEnable()
    {
        actions.Player.Enable(); // CRITICAL: Enable the action map

        // Subscribe to events
        actions.Player.Move.performed += OnMovePerformed;
        actions.Player.Move.canceled += OnMoveCanceled;
    }

    private void OnDisable()
    {
        actions.Player.Disable(); // Good practice

        // Unsubscribe to prevent memory leaks
        actions.Player.Move.performed -= OnMovePerformed;
        actions.Player.Move.canceled -= OnMoveCanceled;
    }

    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        moveInput = Vector2.zero;
    }

    private void Update()
    {
        HandleMovement();
        HandleRotation();
    }

    private void HandleMovement()
    {
        Vector3 moveDirection = new Vector3(moveInput.x, 0f, moveInput.y).normalized;
        Vector3 movement = moveDirection * moveSpeed;
        characterController.Move(movement * Time.deltaTime);
    }

    private void HandleRotation()
    {
        if (moveInput.sqrMagnitude < 0.01f) return;

        Vector3 lookDirection = new Vector3(moveInput.x, 0f, moveInput.y);
        Quaternion targetRotation = Quaternion.LookRotation(lookDirection, Vector3.up);

        // CORRECT way to use smooth time with Slerp
        float rotationFactor = 1f - Mathf.Exp(-10f * Time.deltaTime / rotationSmoothTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationFactor);

        // Alternative (even smoother): use SmoothDamp on angle
        // float targetAngle = Mathf.Atan2(moveInput.x, moveInput.y) * Mathf.Rad2Deg;
        // float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref velocity, rotationSmoothTime);
        // transform.rotation = Quaternion.Euler(0, angle, 0);
    }
}