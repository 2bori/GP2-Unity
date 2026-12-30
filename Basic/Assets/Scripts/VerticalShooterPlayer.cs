using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class VerticalShooterPlayer : MonoBehaviour
{
    [Header("이동 및 전투 수치")]
    public float moveSpeed = 7.5f;
    public float maxHp = 100f;

    [Header("VFX 프리팹 참조")]
    public GameObject playerHitVfx;
    public GameObject playerDestroyVfx;
    public GameObject fireballProjectileVfx;
    public GameObject meleeSlashVfx;
    public GameObject linearLaserVfx;
    public GameObject areaExplosionVfx;
    public GameObject warningCircleVfx;
    public GameObject buffAuraVfx;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Color baseColor;
    private Vector3 baseScale;
    private float currentHp;
    private float buffMultiplier = 1f;
    private bool isDead = false;

    private InputAction moveAction;
    private InputAction fireAction;
    private InputAction bladeAction;
    private InputAction laserAction;
    private InputAction bombAction;
    private InputAction buffAction;
    private InputAction restartAction;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) baseColor = sr.color;
        baseScale = transform.localScale;
        currentHp = maxHp;
        SetupInputActions();
    }

    private void SetupInputActions()
    {
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");

        fireAction = new InputAction("Fire", InputActionType.Button);
        fireAction.AddBinding("<Keyboard>/j");
        fireAction.AddBinding("<Keyboard>/z");

        bladeAction = new InputAction("Blade", InputActionType.Button);
        bladeAction.AddBinding("<Keyboard>/k");
        bladeAction.AddBinding("<Keyboard>/x");

        laserAction = new InputAction("Laser", InputActionType.Button);
        laserAction.AddBinding("<Keyboard>/l");
        laserAction.AddBinding("<Keyboard>/c");

        bombAction = new InputAction("Bomb", InputActionType.Button);
        bombAction.AddBinding("<Keyboard>/u");
        bombAction.AddBinding("<Keyboard>/v");

        buffAction = new InputAction("Buff", InputActionType.Button);
        buffAction.AddBinding("<Keyboard>/i");
        buffAction.AddBinding("<Keyboard>/b");

        restartAction = new InputAction("Restart", InputActionType.Button, "<Keyboard>/r");
    }

    private void OnEnable()
    {
        moveAction.Enable();
        fireAction.Enable();
        bladeAction.Enable();
        laserAction.Enable();
        bombAction.Enable();
        buffAction.Enable();
        restartAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        fireAction.Disable();
        bladeAction.Disable();
        laserAction.Disable();
        bombAction.Disable();
        buffAction.Disable();
        restartAction.Disable();
    }

    private void Update()
    {
        if (restartAction.WasPressedThisFrame() && VerticalShooterGameManager.Instance != null && VerticalShooterGameManager.Instance.IsGameEnded)
        {
            VerticalShooterGameManager.Instance.RestartGame();
            return;
        }

        if (isDead) return;

        HandleMovement();
        HandleSkills();
    }

    private void HandleMovement()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        rb.linearVelocity = input * moveSpeed;

        Vector3 clamped = transform.position;
        clamped.x = Mathf.Clamp(clamped.x, -3.8f, 3.8f);
        clamped.y = Mathf.Clamp(clamped.y, -4.4f, 4.2f);
        transform.position = clamped;

        float targetTilt = -input.x * 16f;
        Quaternion targetRot = Quaternion.Euler(0f, 0f, targetTilt);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, Time.deltaTime * 14f);
    }

    private void HandleSkills()
    {
        if (fireAction.WasPressedThisFrame()) UseFireball();
        if (bladeAction.WasPressedThisFrame()) UseBladeWave();
        if (laserAction.WasPressedThisFrame()) UseLaser();
        if (bombAction.WasPressedThisFrame()) StartCoroutine(UseBombRoutine());
        if (buffAction.WasPressedThisFrame()) UseBuff();
    }

    private void UseFireball()
    {
        if (fireballProjectileVfx == null) return;

        Vector3 spawnPos = transform.position + Vector3.up * 0.55f;
        GameObject proj = Instantiate(fireballProjectileVfx, spawnPos, Quaternion.identity);

        SideViewProjectile oldComp = proj.GetComponent<SideViewProjectile>();
        if (oldComp != null) Destroy(oldComp);

        VerticalShooterBullet bullet = proj.AddComponent<VerticalShooterBullet>();
        bullet.Initialize(true, Vector2.up, 14f, 25f * buffMultiplier);

        if (VerticalShooterJuiceManager.Instance != null)
        {
            VerticalShooterJuiceManager.Instance.PunchScale(transform, new Vector3(-0.08f, 0.14f, 0f), 0.12f);
            VerticalShooterJuiceManager.Instance.TriggerCameraShake(0.05f, 0.04f);
        }
    }

    private void UseBladeWave()
    {
        Vector3 spawnPos = transform.position + Vector3.up * 0.7f;
        if (meleeSlashVfx != null)
        {
            GameObject slash = Instantiate(meleeSlashVfx, spawnPos, Quaternion.Euler(0f, 0f, 90f));
            slash.transform.localScale = new Vector3(1.1f, 1.1f, 1f);
        }

        if (VerticalShooterJuiceManager.Instance != null)
        {
            VerticalShooterJuiceManager.Instance.PunchScale(transform, new Vector3(0.15f, -0.1f, 0f), 0.16f);
            VerticalShooterJuiceManager.Instance.TriggerCameraShake(0.1f, 0.09f);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position + Vector3.up * 1.1f, 1.4f);
        for (int i = 0; i < hits.Length; i++)
        {
            VerticalShooterEnemy enemy = hits[i].GetComponent<VerticalShooterEnemy>();
            if (enemy != null) enemy.TakeDamage(35f * buffMultiplier);

            VerticalShooterBullet bullet = hits[i].GetComponent<VerticalShooterBullet>();
            if (bullet != null && !bullet.isPlayerBullet) Destroy(bullet.gameObject);
        }
    }

    private void UseLaser()
    {
        Vector3 startPos = transform.position + Vector3.up * 0.5f;
        if (linearLaserVfx != null)
        {
            GameObject laser = Instantiate(linearLaserVfx, startPos, Quaternion.identity);
            LinearLineEffect line = laser.GetComponent<LinearLineEffect>();
            if (line != null)
            {
                line.startPoint = Vector2.zero;
                line.endPoint = new Vector2(0f, 9.5f);
            }
        }

        if (VerticalShooterJuiceManager.Instance != null)
        {
            VerticalShooterJuiceManager.Instance.PunchScale(transform, new Vector3(-0.12f, 0.2f, 0f), 0.18f);
            VerticalShooterJuiceManager.Instance.TriggerCameraShake(0.14f, 0.12f);
        }

        RaycastHit2D[] hits = Physics2D.BoxCastAll(startPos, new Vector2(0.55f, 0.2f), 0f, Vector2.up, 9.5f);
        for (int i = 0; i < hits.Length; i++)
        {
            VerticalShooterEnemy enemy = hits[i].collider.GetComponent<VerticalShooterEnemy>();
            if (enemy != null) enemy.TakeDamage(45f * buffMultiplier);
        }
    }

    private IEnumerator UseBombRoutine()
    {
        Vector3 targetPos = transform.position + Vector3.up * 3.2f;
        if (warningCircleVfx != null)
            Instantiate(warningCircleVfx, targetPos, Quaternion.identity);

        if (areaExplosionVfx != null)
            Instantiate(areaExplosionVfx, targetPos, Quaternion.identity);

        yield return new WaitForSeconds(0.32f);

        if (VerticalShooterJuiceManager.Instance != null)
        {
            VerticalShooterJuiceManager.Instance.TriggerHitStop(0.05f, 0.06f);
            VerticalShooterJuiceManager.Instance.TriggerCameraShake(0.32f, 0.28f);
            VerticalShooterJuiceManager.Instance.FlashScreen(new Color(1f, 0.7f, 0.25f, 0.32f), 0.25f);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(targetPos, 2.2f);
        for (int i = 0; i < hits.Length; i++)
        {
            VerticalShooterEnemy enemy = hits[i].GetComponent<VerticalShooterEnemy>();
            if (enemy != null) enemy.TakeDamage(85f * buffMultiplier);

            VerticalShooterBullet bullet = hits[i].GetComponent<VerticalShooterBullet>();
            if (bullet != null && !bullet.isPlayerBullet) Destroy(bullet.gameObject);
        }
    }

    private void UseBuff()
    {
        if (buffAuraVfx != null)
        {
            GameObject aura = Instantiate(buffAuraVfx, transform.position, Quaternion.identity, transform);
            Destroy(aura, 4f);
        }

        if (VerticalShooterJuiceManager.Instance != null)
        {
            VerticalShooterJuiceManager.Instance.PunchScale(transform, new Vector3(0.22f, 0.22f, 0f), 0.25f);
            VerticalShooterJuiceManager.Instance.FlashScreen(new Color(0.2f, 0.9f, 1f, 0.2f), 0.25f);
            VerticalShooterJuiceManager.Instance.SpawnFloatingText(transform.position + Vector3.up * 0.7f, "POWER UP!", new Color(0.3f, 0.95f, 1f, 1f), 32f);
        }

        StopCoroutine(nameof(BuffRoutine));
        StartCoroutine(nameof(BuffRoutine));
    }

    private IEnumerator BuffRoutine()
    {
        buffMultiplier = 1.5f;
        yield return new WaitForSeconds(4f);
        buffMultiplier = 1f;
    }

    public void TakeDamage(float dmg)
    {
        if (isDead) return;

        currentHp = Mathf.Max(0f, currentHp - dmg);
        if (VerticalShooterGameManager.Instance != null)
            VerticalShooterGameManager.Instance.UpdatePlayerHP(currentHp, maxHp);

        if (playerHitVfx != null)
            Instantiate(playerHitVfx, transform.position, Quaternion.identity);

        if (VerticalShooterJuiceManager.Instance != null)
        {
            VerticalShooterJuiceManager.Instance.TriggerHitStop(0.05f, 0.05f);
            VerticalShooterJuiceManager.Instance.TriggerCameraShake(0.25f, 0.24f);
            VerticalShooterJuiceManager.Instance.FlashScreen(new Color(1f, 0.12f, 0.2f, 0.38f), 0.28f);
            VerticalShooterJuiceManager.Instance.PunchScale(transform, new Vector3(-0.2f, -0.2f, 0f), 0.2f);
            VerticalShooterJuiceManager.Instance.SpawnFloatingText(transform.position + Vector3.up * 0.5f, $"-{Mathf.RoundToInt(dmg)}", new Color(1f, 0.25f, 0.35f, 1f), 32f);
        }

        StartCoroutine(DamageFlashRoutine());

        if (currentHp <= 0f)
        {
            Die();
        }
    }

    private IEnumerator DamageFlashRoutine()
    {
        if (sr != null)
        {
            sr.color = new Color(1f, 0.25f, 0.25f, 1f);
            yield return new WaitForSeconds(0.12f);
            sr.color = baseColor;
        }
    }

    private void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;

        if (playerDestroyVfx != null)
        {
            GameObject vfx = Instantiate(playerDestroyVfx, transform.position, Quaternion.identity);
            vfx.transform.localScale = new Vector3(1.8f, 1.8f, 1f);
        }

        if (VerticalShooterJuiceManager.Instance != null)
        {
            VerticalShooterJuiceManager.Instance.TriggerHitStop(0.14f, 0.03f);
            VerticalShooterJuiceManager.Instance.TriggerCameraShake(0.5f, 0.42f);
            VerticalShooterJuiceManager.Instance.FlashScreen(new Color(1f, 0.1f, 0.15f, 0.55f), 0.45f);
        }

        if (sr != null) sr.enabled = false;
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (VerticalShooterGameManager.Instance != null)
            VerticalShooterGameManager.Instance.TriggerGameOver();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        VerticalShooterEnemy enemy = other.GetComponent<VerticalShooterEnemy>();
        if (enemy != null)
        {
            TakeDamage(25f);
        }
    }
}
