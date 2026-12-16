using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    [Header("이동 설정 (WASD)")]
    [Tooltip("초당 기본 이동 속도")]
    public float moveSpeed = 5.0f;

    [Header("대시 설정 (Spacebar)")]
    [Tooltip("대시 시 이동 속도")]
    public float dashSpeed = 15.0f;
    [Tooltip("대시 지속 시간 (초)")]
    public float dashDuration = 0.2f;
    [Tooltip("대시 재사용 대기 시간 (초)")]
    public float dashCooldown = 1.0f;

    [Header("입력 설정 (비워두면 자동 할당)")]
    public InputAction moveAction;
    public InputAction dashAction;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 lastMoveDirection = Vector2.right;

    private bool isDashing = false;
    private bool canDash = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // 2D 탑다운 이동 기본 물리 설정
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        // 1. WASD 2D Vector 바인딩 자동 생성
        if (moveAction == null || moveAction.bindings.Count == 0)
        {
            moveAction = new InputAction("Move", InputActionType.Value);
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
        }

        // 2. 스페이스바 대시 바인딩 자동 생성
        if (dashAction == null || dashAction.bindings.Count == 0)
        {
            dashAction = new InputAction("Dash", InputActionType.Button, "<Keyboard>/space");
        }
    }

    void OnEnable()
    {
        moveAction.Enable();
        dashAction.Enable();
        dashAction.performed += OnDashPerformed;
    }

    void OnDisable()
    {
        dashAction.performed -= OnDashPerformed;
        moveAction.Disable();
        dashAction.Disable();
    }

    void Update()
    {
        // 대시 중에는 일반 방향 입력 갱신을 멈춤
        if (isDashing) return;

        // WASD 입력 벡터 읽기
        moveInput = moveAction.ReadValue<Vector2>();

        // 멈췄을 때도 마지막으로 이동한 방향으로 대시할 수 있도록 방향 저장
        if (moveInput.sqrMagnitude > 0.01f)
        {
            lastMoveDirection = moveInput.normalized;
        }
    }

    void FixedUpdate()
    {
        // 대시 중에는 대시 속도를 유지하기 위해 일반 이동 덮어쓰기 방지
        if (isDashing) return;

        // WASD 물리 이동
        rb.linearVelocity = moveInput * moveSpeed;
    }

    private void OnDashPerformed(InputAction.CallbackContext context)
    {
        if (canDash && !isDashing)
        {
            StartCoroutine(DashCoroutine());
        }
    }

    private IEnumerator DashCoroutine()
    {
        canDash = false;
        isDashing = true;

        // 현재 누르고 있는 방향이 있으면 그 방향으로, 멈춰 있으면 마지막 방향으로 대시
        Vector2 dashDir = moveInput.sqrMagnitude > 0.01f ? moveInput.normalized : lastMoveDirection;
        rb.linearVelocity = dashDir * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);

        canDash = true;
    }
}
