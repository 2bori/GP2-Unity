using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    private float baseMoveSpeed;
    private float speedMultiplier = 1f;
    private float speedBoostTimer = 0f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private InputAction moveAction;

    private bool isStunned = false;
    private float stunTimer = 0f;

    private Vector2 knockbackVelocity = Vector2.zero;
    private float knockbackTimer = 0f;

    void Awake()
    {
        gameObject.tag = "Player";
        baseMoveSpeed = moveSpeed;

        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;

        BoxCollider2D col = GetComponent<BoxCollider2D>();
        col.isTrigger = false;

        moveAction = new InputAction("Move", binding: "<Gamepad>/leftStick");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
    }

    void OnEnable()
    {
        moveAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
    }

    void Update()
    {
        if (speedBoostTimer > 0f)
        {
            speedBoostTimer -= Time.deltaTime;
            if (speedBoostTimer <= 0f)
            {
                speedMultiplier = 1f;
            }
        }

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
            if (knockbackTimer <= 0f)
            {
                knockbackVelocity = Vector2.zero;
            }
        }

        if (isStunned)
        {
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0f)
            {
                isStunned = false;
            }
            moveInput = Vector2.zero;
            return;
        }

        moveInput = moveAction.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        if (knockbackTimer > 0f)
        {
            rb.linearVelocity = knockbackVelocity;
            return;
        }

        rb.linearVelocity = moveInput * (baseMoveSpeed * speedMultiplier);
    }

    public void ApplyStun(float duration)
    {
        isStunned = true;
        stunTimer = duration;
        rb.linearVelocity = Vector2.zero;
    }

    public void ApplySpeedBoost(float multiplier, float duration)
    {
        speedMultiplier = multiplier;
        speedBoostTimer = duration;
    }

    public void ApplyKnockback(Vector2 direction, float force, float duration = 0.25f)
    {
        knockbackVelocity = direction.normalized * force;
        knockbackTimer = duration;
    }
}
