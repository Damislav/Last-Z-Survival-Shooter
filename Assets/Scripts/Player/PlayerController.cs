using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    [SerializeField] private Animator animator;

    public static Action<float, float> onChangePlayerSpeed;
    public static Action<float, float, float> onBoostActivated;

    [SerializeField] private float normalMovementSpeed = 15f;
    [SerializeField] private float movementSpeed;

    private float rightEnd = 6.30f;
    private float leftEnd = -6.30f;

    [Header("Player Animation")]
    private Vector3 moveDirection;
    [SerializeField] private float forwardSpeed = 5f;
    [SerializeField] private float sideSpeed = 5f;
    [SerializeField] private float maxSideDistance = 3f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        movementSpeed = normalMovementSpeed;
        onChangePlayerSpeed += OnChangePlayerSpeed;
    }

    void Update()
    {
        HandleTouchInput();
        HandleKeyboardInput();
        ClampPosition();

    }

    private void HandleTouchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                Vector3 move = new Vector3(touch.deltaPosition.x * 0.01f, 0, 0); // Normalize movement
                transform.position += move * movementSpeed * Time.deltaTime;
            }
        }
    }

    private void HandleKeyboardInput()
    {
        float horizontalInput = Input.GetAxis("Horizontal"); // A/D or Left/Right Arrow
        Vector3 targetPosition = transform.position + Vector3.right * horizontalInput * sideSpeed * Time.deltaTime;
        transform.position += new Vector3(horizontalInput, 0, 0) * movementSpeed * Time.deltaTime;

        transform.position = targetPosition;
        // Set animation parameter
        animator.SetFloat("MoveX", horizontalInput);
    }

    private void ClampPosition()
    {
        float clampedX = Mathf.Clamp(transform.position.x, leftEnd, rightEnd);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }

    private void OnChangePlayerSpeed(float speedMultiplier, float duration)
    {
        movementSpeed = movementSpeed * speedMultiplier;
        Invoke(nameof(ResetSpeed), duration);
    }

    // Reset to Normal Speed
    private void ResetSpeed()
    {
        movementSpeed = normalMovementSpeed;
    }

    void OnDestroy()
    {
        onChangePlayerSpeed -= OnChangePlayerSpeed;
    }


}
