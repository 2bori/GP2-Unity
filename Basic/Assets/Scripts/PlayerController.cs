using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;

    [Header("Variable Jump")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float maxJumpHoldTime = 0.25f;
    [SerializeField] private float jumpHoldForce = 25f;
    [SerializeField, Range(0.1f, 1f)] private float jumpCutMultiplier = 0.5f;

    [Header("Knockback")]
    [SerializeField] private float knockbackControlLockTime = 0.2f;

    private Rigidbody2D rb;
    private InputAction moveAction;
    private InputAction jumpAction;

    private float moveInputX;
    private bool isGrounded;
    private bool isJumping;
    private float jumpTimeCounter;

    private bool canDoubleJumpBuff;
    private bool hasDoubleJumpCharge;
    private Coroutine doubleJumpBuffCoroutine;

    private float knockbackTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        jumpAction.started += OnJumpStarted;
        jumpAction.canceled += OnJumpCanceled;
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
    }

    private void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        moveInputX = input.x;

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        if (knockbackTimer <= 0f)
        {
            rb.linearVelocity = new Vector2(moveInputX * moveSpeed, rb.linearVelocity.y);
        }

        if (isJumping && jumpAction.IsPressed())
        {
            if (jumpTimeCounter > 0f)
            {
                rb.AddForce(Vector2.up * jumpHoldForce, ForceMode2D.Force);
                jumpTimeCounter -= Time.fixedDeltaTime;
            }
            else
            {
                isJumping = false;
            }
        }
    }

    private void OnJumpStarted(InputAction.CallbackContext context)
    {
        if (isGrounded)
        {
            PerformJump();
            if (canDoubleJumpBuff)
            {
                hasDoubleJumpCharge = true;
            }
        }
        else if (canDoubleJumpBuff && hasDoubleJumpCharge)
        {
            hasDoubleJumpCharge = false;
            PerformJump();
        }
    }

    private void PerformJump()
    {
        isGrounded = false;
        isJumping = true;
        jumpTimeCounter = maxJumpHoldTime;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void OnJumpCanceled(InputAction.CallbackContext context)
    {
        isJumping = false;
        if (rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
        }
    }

    public void ActivateDoubleJump(float duration)
    {
        if (doubleJumpBuffCoroutine != null)
        {
            StopCoroutine(doubleJumpBuffCoroutine);
        }
        doubleJumpBuffCoroutine = StartCoroutine(DoubleJumpBuffRoutine(duration));
    }

    private IEnumerator DoubleJumpBuffRoutine(float duration)
    {
        canDoubleJumpBuff = true;
        hasDoubleJumpCharge = true;
        yield return new WaitForSeconds(duration);
        canDoubleJumpBuff = false;
        hasDoubleJumpCharge = false;
        doubleJumpBuffCoroutine = null;
    }

    public void ApplyKnockback(Vector2 velocity)
    {
        knockbackTimer = knockbackControlLockTime;
        isJumping = false;
        rb.linearVelocity = velocity;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    isGrounded = true;
                    if (canDoubleJumpBuff)
                    {
                        hasDoubleJumpCharge = true;
                    }
                    return;
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
