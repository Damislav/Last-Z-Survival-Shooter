using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    // Event to notify other systems when player speed changes
    public static Action<float, float> onChangePlayerSpeed;
    // Event to notify other systems when boost is activated
    public static Action<float, float, float> onBoostActivated;

    // Normal movement speed
    [SerializeField] private float normalMovementSpeed = 15f;
    // Current movement speed
    [SerializeField] private float movementSpeed;

    // Right boundary
    private float rightEnd = 6.30f;
    // Left boundary
    private float leftEnd = -6.30f;

        
    [Header("Player Animation")]
    private Vector3 moveDirection;
    // Forward speed
    [SerializeField] private float forwardSpeed = 5f;
    // Side speed
    [SerializeField] private float sideSpeed = 5f;
    // Maximum side distance
    [SerializeField] private float maxSideDistance = 3f;

    private void Awake()
    {
        // Set the singleton instance
        if (Instance == null)
        {
            // First instance - set as singleton
            Instance = this;
        }
        else
        {
            // Destroy duplicate instances
            Destroy(gameObject);
        }

    }

    private void Start()
    {
        // Set initial movement speed
        movementSpeed = normalMovementSpeed;
        // Subscribe to speed change events
        onChangePlayerSpeed += OnChangePlayerSpeed;
    }

    void Update()
    {
        // Handle input
        HandleTouchInput();
        HandleKeyboardInput();
        // Clamp position
        ClampPosition();

    }

    private void HandleTouchInput()
    {
        // Check if there's a touch input
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                // Move the player based on touch delta position
                Vector3 move = new Vector3(touch.deltaPosition.x * 0.01f, 0, 0); // Normalize movement
                // Apply movement
                transform.position += move * movementSpeed * Time.deltaTime;
            }
        }
    }

    private void HandleKeyboardInput()
    {
        // Get horizontal input (A/D or Left/Right Arrow)
        float horizontalInput = Input.GetAxis("Horizontal");
        // Calculate target position
        Vector3 targetPosition = transform.position + Vector3.right * horizontalInput * sideSpeed * Time.deltaTime;
        // Move the player
        transform.position += new Vector3(horizontalInput, 0, 0) * movementSpeed * Time.deltaTime;
        // Clamp the position
        transform.position = targetPosition;

        // Set animation parameter
        PlayerAnimationController.Instance.animator.SetFloat("MoveX", horizontalInput);
    }

    private void ClampPosition()
    {
        // Clamp the player's position within the boundaries
        float clampedX = Mathf.Clamp(transform.position.x, leftEnd, rightEnd);
        // Update the player's position
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }

    private void OnChangePlayerSpeed(float speedMultiplier, float duration)
    {
        // Multiply the current movement speed by the speed multiplier
        movementSpeed = movementSpeed * speedMultiplier;
        // Reset the speed after the specified duration
        Invoke(nameof(ResetSpeed), duration);
    }

    // Reset to Normal Speed
    private void ResetSpeed()
    {
        // Reset the movement speed to the normal value
        movementSpeed = normalMovementSpeed;
    }

    void OnDestroy()
    {
        // Unsubscribe from speed change events
        onChangePlayerSpeed -= OnChangePlayerSpeed;
    }


}
