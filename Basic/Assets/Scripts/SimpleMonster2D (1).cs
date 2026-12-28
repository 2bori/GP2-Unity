using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class SimpleMonster2D : MonoBehaviour
{
    [Header("2D 몬스터 설정")]
    public int maxHp = 80;
    public int currentHp;
    public int attackDamage = 15;
    public float attackInterval = 2.0f;
    public float detectRange = 7.0f;
    public float attackRange = 1.6f;
    public float moveSpeed = 2.8f;

    private Transform playerTarget;
    private Rigidbody2D rb;
    private Animator animator;
    private Combat2DHealthBar healthBar;
    private float attackTimer;
    private bool isDead;

    private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int DeathHash = Animator.StringToHash("Death");

    private void Start()
    {
        currentHp = maxHp;
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        animator = GetComponent<Animator>();

        healthBar = Combat2DHealthBar.AttachTo(transform, new Vector3(0f, 2.35f, 0f), new Color(0.92f, 0.22f, 0.22f));
        healthBar.UpdateRatio(currentHp, maxHp);

        GameObject playerObj = GameObject.Find("Player_Knight_2D");
        if (playerObj != null)
        {
            playerTarget = playerObj.transform;
        }
    }

    private void Update()
    {
        if (isDead || playerTarget == null)
        {
            if (animator != null) animator.SetBool(IsWalkingHash, false);
            return;
        }

        Vector2 diff = (Vector2)playerTarget.position - (Vector2)transform.position;
        float dist = diff.magnitude;

        if (dist <= detectRange)
        {
            if (Mathf.Abs(diff.x) > 0.05f)
            {
                Vector3 scale = transform.localScale;
                scale.x = Mathf.Abs(scale.x) * (diff.x > 0 ? 1f : -1f);
                transform.localScale = scale;
            }

            if (dist > attackRange)
            {
                rb.linearVelocity = diff.normalized * moveSpeed;
                if (animator != null) animator.SetBool(IsWalkingHash, true);
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
                if (animator != null) animator.SetBool(IsWalkingHash, false);

                attackTimer += Time.deltaTime;
                if (attackTimer >= attackInterval)
                {
                    attackTimer = 0f;
                    if (animator != null) animator.SetTrigger(AttackHash);
                    playerTarget.SendMessage("TakeDamage", attackDamage, SendMessageOptions.DontRequireReceiver);
                }
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            if (animator != null) animator.SetBool(IsWalkingHash, false);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHp = Mathf.Max(0, currentHp - damage);
        if (healthBar != null) healthBar.UpdateRatio(currentHp, maxHp);

        DamagePopup2D.Spawn(transform.position + Vector3.up * 2.0f, damage, new Color(1.0f, 0.88f, 0.20f));

        if (currentHp <= 0)
        {
            isDead = true;
            rb.linearVelocity = Vector2.zero;
            GetComponent<Collider2D>().enabled = false;
            if (animator != null) animator.SetTrigger(DeathHash);
            Destroy(gameObject, 1.0f);
        }
        else
        {
            if (animator != null) animator.SetTrigger(HitHash);
        }
    }
}
