using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class ArmoredPlayer2DController : MonoBehaviour
{
    [Header("2D 전투 및 능력치 설정")]
    public int maxHp = 100;
    public int currentHp;
    public float moveSpeed = 5f;
    public int attackDamage = 25;
    public float attackRange = 1.6f;
    public LayerMask monsterLayer;

    private Animator animator;
    private Rigidbody2D rb;
    private Combat2DHealthBar healthBar;

    private InputAction moveAction;
    private InputAction attackAction;
    private InputAction guardAction;

    private Vector2 moveInput;
    private bool isGuarding;
    private bool isDead;
    private float facingDir = 1f;

    private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");
    private static readonly int IsGuardingHash = Animator.StringToHash("IsGuarding");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int DeathHash = Animator.StringToHash("Death");

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        currentHp = maxHp;

        SetupInputActions();
    }

    private void Start()
    {
        // 머리 위 녹색 체력바 자동 부착
        healthBar = Combat2DHealthBar.AttachTo(transform, new Vector3(0f, 2.25f, 0f), new Color(0.22f, 0.85f, 0.35f));
        healthBar.UpdateRatio(currentHp, maxHp);
    }

    private void SetupInputActions()
    {
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        attackAction = new InputAction("Attack", InputActionType.Button, "<Mouse>/leftButton");
        attackAction.performed += ctx => OnAttack();

        guardAction = new InputAction("Guard", InputActionType.Button, "<Keyboard>/leftShift");
        guardAction.started += ctx => SetGuard(true);
        guardAction.canceled += ctx => SetGuard(false);
    }

    private void OnEnable()
    {
        moveAction.Enable();
        attackAction.Enable();
        guardAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        attackAction.Disable();
        guardAction.Disable();
    }

    private void Update()
    {
        if (isDead) return;

        moveInput = moveAction.ReadValue<Vector2>();

        if (!isGuarding && Mathf.Abs(moveInput.x) > 0.01f)
        {
            facingDir = moveInput.x > 0 ? 1f : -1f;
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * facingDir;
            transform.localScale = scale;
        }

        bool isMoving = moveInput.sqrMagnitude >= 0.01f && !isGuarding;
        animator.SetBool(IsWalkingHash, isMoving);
    }

    private void FixedUpdate()
    {
        if (isDead || isGuarding)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = moveInput.normalized * moveSpeed;
    }

    private void OnAttack()
    {
        if (isDead || isGuarding) return;

        animator.SetTrigger(AttackHash);

        Vector2 attackOrigin = (Vector2)transform.position + new Vector2(facingDir * 0.9f, 0.8f);
        Collider2D[] hitMonsters = Physics2D.OverlapCircleAll(attackOrigin, attackRange, monsterLayer);
        foreach (Collider2D col in hitMonsters)
        {
            col.SendMessage("TakeDamage", attackDamage, SendMessageOptions.DontRequireReceiver);
        }
    }

    private void SetGuard(bool state)
    {
        if (isDead) return;
        isGuarding = state;
        animator.SetBool(IsGuardingHash, isGuarding);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        if (isGuarding)
        {
            animator.Play("Guard", 0, 0f);
            damage = Mathf.RoundToInt(damage * 0.2f);
            DamagePopup2D.Spawn(transform.position + Vector3.up * 1.9f, damage, new Color(0.35f, 0.80f, 1.0f), "GUARD ");
        }
        else
        {
            animator.SetTrigger(HitHash);
            DamagePopup2D.Spawn(transform.position + Vector3.up * 1.9f, damage, new Color(1.0f, 0.28f, 0.25f));
        }

        currentHp = Mathf.Max(0, currentHp - damage);
        if (healthBar != null) healthBar.UpdateRatio(currentHp, maxHp);

        if (currentHp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        animator.SetTrigger(DeathHash);
        rb.linearVelocity = Vector2.zero;
        GetComponent<Collider2D>().enabled = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector2 attackOrigin = (Vector2)transform.position + new Vector2(facingDir * 0.9f, 0.8f);
        Gizmos.DrawWireSphere(attackOrigin, attackRange);
    }
}
