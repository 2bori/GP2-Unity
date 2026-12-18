using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Car : MonoBehaviour
{
    [Header("이동 및 점프 설정")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 7f;

    [Header("연료 및 아이템 현황")]
    [SerializeField] private float currentFuel = 100f;
    [SerializeField] private float maxFuel = 100f;
    [SerializeField] private int drumCount = 0;

    [Header("자동차 부품 연결")]
    [SerializeField] private Top topPart;
    [SerializeField] private Bottom bottomPart;
    [SerializeField] private Window windowPart;
    [SerializeField] private Frontwheel frontWheel;
    [SerializeField] private Backwheel backWheel;

    private Rigidbody2D rb;
    private InputAction moveAction;
    private InputAction jumpAction;
    private float moveInput;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (topPart == null) topPart = GetComponentInChildren<Top>();
        if (bottomPart == null) bottomPart = GetComponentInChildren<Bottom>();
        if (windowPart == null) windowPart = GetComponentInChildren<Window>();
        if (frontWheel == null) frontWheel = GetComponentInChildren<Frontwheel>();
        if (backWheel == null) backWheel = GetComponentInChildren<Backwheel>();

        moveAction = new InputAction(name: "Move", type: InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/rightArrow");
        moveAction.AddBinding("<Gamepad>/leftStick/x");

        jumpAction = new InputAction(name: "Jump", type: InputActionType.Button);
        jumpAction.AddBinding("<Keyboard>/space");
        jumpAction.AddBinding("<Keyboard>/w");
        jumpAction.AddBinding("<Keyboard>/upArrow");
        jumpAction.AddBinding("<Gamepad>/buttonSouth");
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        jumpAction.performed += OnJumpPerformed;
    }

    private void OnDisable()
    {
        jumpAction.performed -= OnJumpPerformed;
        moveAction.Disable();
        jumpAction.Disable();

        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }
    }

    private void Update()
    {
        moveInput = moveAction.ReadValue<float>();

        bool isMoving = Mathf.Abs(moveInput) > 0.01f;

        if (isMoving)
        {
            if (bottomPart != null) bottomPart.Shake();
            if (topPart != null) topPart.Bounce();
            if (windowPart != null) windowPart.Vibrate();
            if (frontWheel != null) frontWheel.Spin(moveInput);
            if (backWheel != null) backWheel.Spin(moveInput);
        }
        else
        {
            if (bottomPart != null) bottomPart.StopShake();
            if (topPart != null) topPart.ResetBounce();
            if (windowPart != null) windowPart.ResetVibrate();
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Object"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    isGrounded = true;
                    break;
                }
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Object"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    isGrounded = true;
                    break;
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Object"))
        {
            isGrounded = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<FuelCan>(out FuelCan fuelCan))
        {
            AddFuel(fuelCan.FuelAmount);
            Destroy(other.gameObject);
        }
        else if (other.TryGetComponent<DrumCan>(out DrumCan drumCan))
        {
            CollectDrum(drumCan.ScoreValue);
            Destroy(other.gameObject);
        }
    }

    public void AddFuel(float amount)
    {
        currentFuel = Mathf.Clamp(currentFuel + amount, 0f, maxFuel);
        Debug.Log($"연료통 획득! 현재 연료: {currentFuel}/{maxFuel}");
    }

    public void CollectDrum(int value)
    {
        drumCount += value;
        Debug.Log($"드럼통 획득! 총 드럼통 수: {drumCount}");
    }
}
