using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class SideViewCombatPlayer : MonoBehaviour
{
    [Header("이동 및 전투 수치")]
    public float moveSpeed = 6f;
    public float jumpForce = 11f;

    [Header("VFX 프리팹 참조")]
    public GameObject playerHitVfx;
    public GameObject meleeSlashVfx;
    public GameObject magicProjectileVfx;
    public GameObject areaExplosionVfx;
    public GameObject buffAuraVfx;
    public GameObject linearLaserVfx;
    public GameObject warningCircleVfx;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private float facingDir = 1f;
    private bool isGrounded = true;
    private float buffMultiplier = 1f;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction meleeAction;
    private InputAction projectileAction;
    private InputAction explosionAction;
    private InputAction laserAction;
    private InputAction buffAction;
    private InputAction selfHitTestAction;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        SetupEmbeddedInputActions();
    }

    private void SetupEmbeddedInputActions()
    {
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/rightArrow");

        jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        meleeAction = new InputAction("Melee", InputActionType.Button, "<Keyboard>/j");
        projectileAction = new InputAction("Projectile", InputActionType.Button, "<Keyboard>/k");
        explosionAction = new InputAction("Explosion", InputActionType.Button, "<Keyboard>/l");
        laserAction = new InputAction("Laser", InputActionType.Button, "<Keyboard>/u");
        buffAction = new InputAction("Buff", InputActionType.Button, "<Keyboard>/i");
        selfHitTestAction = new InputAction("SelfHitTest", InputActionType.Button, "<Keyboard>/h");
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        meleeAction.Enable();
        projectileAction.Enable();
        explosionAction.Enable();
        laserAction.Enable();
        buffAction.Enable();
        selfHitTestAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        meleeAction.Disable();
        projectileAction.Disable();
        explosionAction.Disable();
        laserAction.Disable();
        buffAction.Disable();
        selfHitTestAction.Disable();
    }

    private void Update()
    {
        HandleMovement();
        HandleSkillInputs();
    }

    private void HandleMovement()
    {
        float moveInput = moveAction.ReadValue<float>();
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (Mathf.Abs(moveInput) > 0.01f)
        {
            facingDir = Mathf.Sign(moveInput);
            transform.localScale = new Vector3(facingDir, 1f, 1f);
        }

        if (jumpAction.WasPressedThisFrame() && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }
    }

    private void HandleSkillInputs()
    {
        if (meleeAction.WasPressedThisFrame())
        {
            UseMeleeSlash();
        }
        if (projectileAction.WasPressedThisFrame())
        {
            UseMagicProjectile();
        }
        if (explosionAction.WasPressedThisFrame())
        {
            StartCoroutine(UseAreaExplosionRoutine());
        }
        if (laserAction.WasPressedThisFrame())
        {
            UseLinearLaser();
        }
        if (buffAction.WasPressedThisFrame())
        {
            UseBuffAura();
        }
        if (selfHitTestAction.WasPressedThisFrame())
        {
            TakePlayerHit();
        }
    }

    private void UseMeleeSlash()
    {
        Vector3 spawnPos = transform.position + new Vector3(facingDir * 0.55f, 0f, 0f);
        if (meleeSlashVfx != null)
        {
            GameObject vfx = Instantiate(meleeSlashVfx, spawnPos, Quaternion.identity);
            vfx.transform.localScale = new Vector3(facingDir, 1f, 1f);
        }

        Vector2 hitCenter = (Vector2)transform.position + new Vector2(facingDir * 1.1f, 0f);
        Collider2D[] hits = Physics2D.OverlapCircleAll(hitCenter, 0.95f);
        for (int i = 0; i < hits.Length; i++)
        {
            SideViewDummyEnemy enemy = hits[i].GetComponent<SideViewDummyEnemy>();
            if (enemy != null) enemy.TakeDamage(30f * buffMultiplier);
        }
    }

    private void UseMagicProjectile()
    {
        Vector3 spawnPos = transform.position + new Vector3(facingDir * 0.65f, 0f, 0f);
        if (magicProjectileVfx != null)
        {
            GameObject proj = Instantiate(magicProjectileVfx, spawnPos, Quaternion.identity);
            SideViewProjectile script = proj.GetComponent<SideViewProjectile>();
            if (script != null) script.Initialize(facingDir);
        }
    }

    private IEnumerator UseAreaExplosionRoutine()
    {
        Vector3 targetPos = transform.position + new Vector3(facingDir * 2.8f, -0.35f, 0f);

        if (warningCircleVfx != null)
            Instantiate(warningCircleVfx, targetPos, Quaternion.identity);

        if (areaExplosionVfx != null)
            Instantiate(areaExplosionVfx, targetPos, Quaternion.identity);

        yield return new WaitForSeconds(0.35f);

        Collider2D[] hits = Physics2D.OverlapCircleAll(targetPos, 1.35f);
        for (int i = 0; i < hits.Length; i++)
        {
            SideViewDummyEnemy enemy = hits[i].GetComponent<SideViewDummyEnemy>();
            if (enemy != null) enemy.TakeDamage(60f * buffMultiplier);
        }
    }

    private void UseLinearLaser()
    {
        Vector3 startPos = transform.position + new Vector3(facingDir * 0.5f, 0f, 0f);
        if (linearLaserVfx != null)
        {
            GameObject laser = Instantiate(linearLaserVfx, startPos, Quaternion.identity);
            LinearLineEffect lineScript = laser.GetComponent<LinearLineEffect>();
            if (lineScript != null)
            {
                lineScript.startPoint = Vector2.zero;
                lineScript.endPoint = new Vector2(facingDir * 4.5f, 0f);
            }
        }

        RaycastHit2D[] hits = Physics2D.RaycastAll(startPos, Vector2.right * facingDir, 4.5f);
        for (int i = 0; i < hits.Length; i++)
        {
            SideViewDummyEnemy enemy = hits[i].collider.GetComponent<SideViewDummyEnemy>();
            if (enemy != null) enemy.TakeDamage(45f * buffMultiplier);
        }
    }

    private void UseBuffAura()
    {
        if (buffAuraVfx != null)
        {
            GameObject aura = Instantiate(buffAuraVfx, transform.position + new Vector3(0f, -0.55f, 0f), Quaternion.identity, transform);
            Destroy(aura, 4f);
        }
        StartCoroutine(BuffTimerRoutine());
    }

    private IEnumerator BuffTimerRoutine()
    {
        buffMultiplier = 1.5f;
        yield return new WaitForSeconds(4f);
        buffMultiplier = 1f;
    }

    public void TakePlayerHit()
    {
        if (playerHitVfx != null)
            Instantiate(playerHitVfx, transform.position, Quaternion.identity);

        StartCoroutine(PlayerHitFlash());
    }

    private IEnumerator PlayerHitFlash()
    {
        if (sr != null)
        {
            sr.color = Color.red;
            yield return new WaitForSeconds(0.12f);
            sr.color = Color.white;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts.Length > 0 && collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
        }
    }
}
