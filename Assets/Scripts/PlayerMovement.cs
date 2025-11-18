using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class TopDownMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Player controls;
    private Vector2 movementInput;

    private void Awake()
    {
        // Initialize the input actions and Rigidbody2D
        controls = new Player();
        rb = GetComponent<Rigidbody2D>();

        // Subscribe to movement input
        controls.PlayerControls.Move.performed += ctx => movementInput = ctx.ReadValue<Vector2>();
        controls.PlayerControls.Move.canceled += ctx => movementInput = Vector2.zero;
    }

    private void OnEnable()
    {
        controls.PlayerControls.Enable();
    }

    private void OnDisable()
    {
        controls.PlayerControls.Disable();
    }

    private void Start()
    {
        // Ensure correct Rigidbody2D settings for top-down movement
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;           // No gravity for top-down
        rb.freezeRotation = true;       // Prevent spinning
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    private void FixedUpdate()
    {
        // Apply movement smoothly
        rb.linearVelocity = movementInput * moveSpeed;
    }
}