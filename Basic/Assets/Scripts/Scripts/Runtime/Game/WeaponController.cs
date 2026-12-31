using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ClickShooterGame
{
    /// <summary>
    /// [GameScene 전용] 내장 New Input System InputAction으로 마우스 클릭 사격, 재장전, 3종 총기 발사 판정만 담당합니다.
    /// </summary>
    public class WeaponController : MonoBehaviour
    {
        [Header("Combat Parameters")]
        public float reloadDuration = 1.2f;
        public LayerMask enemyLayer = ~0;

        [Header("References")]
        public GameRoundController roundController;

        public int CurrentAmmo { get; private set; }
        public bool IsReloading { get; private set; }

        private InputAction fireAction;
        private InputAction reloadAction;
        private InputAction pointerPosAction;

        private float nextFireTime;
        private Camera mainCam;

        public event Action<int, int, bool> OnAmmoChanged;

        private void Awake()
        {
            GameManager.EnsureInstance();
            mainCam = Camera.main;

            fireAction = new InputAction(name: "Fire", type: InputActionType.Button, binding: "<Mouse>/leftButton");
            reloadAction = new InputAction(name: "Reload", type: InputActionType.Button);
            reloadAction.AddBinding("<Keyboard>/r");
            reloadAction.AddBinding("<Mouse>/rightButton");
            pointerPosAction = new InputAction(name: "PointerPosition", type: InputActionType.Value, binding: "<Pointer>/position");
        }

        private void OnEnable()
        {
            fireAction.Enable();
            reloadAction.Enable();
            pointerPosAction.Enable();
            reloadAction.performed += OnReloadPerformed;
        }

        private void OnDisable()
        {
            reloadAction.performed -= OnReloadPerformed;
            fireAction.Disable();
            reloadAction.Disable();
            pointerPosAction.Disable();
        }

        private void Start()
        {
            CurrentAmmo = GameManager.Instance.GetEffectiveMagazine();
            NotifyAmmo();
        }

        private void Update()
        {
            if (roundController != null && !roundController.IsRoundActive) return;
            if (IsReloading) return;

            WeaponConfig cfg = GameManager.Instance.GetCurrentWeaponConfig();
            bool trigger = (cfg.type == WeaponType.AutoRifle)
                ? fireAction.IsPressed()
                : fireAction.WasPressedThisFrame();

            if (trigger && Time.time >= nextFireTime)
            {
                TryFire(cfg);
            }
        }

        private void TryFire(WeaponConfig cfg)
        {
            if (CurrentAmmo <= 0)
            {
                StartCoroutine(ReloadRoutine());
                return;
            }

            CurrentAmmo--;
            nextFireTime = Time.time + cfg.fireInterval;
            NotifyAmmo();

            Vector2 screenPos = pointerPosAction.ReadValue<Vector2>();
            if (mainCam == null) mainCam = Camera.main;

            int damage = GameManager.Instance.GetEffectiveDamage();
            float hitRadius = GameManager.Instance.aimAssistRadius;

            for (int i = 0; i < cfg.pelletCount; i++)
            {
                Ray ray = mainCam.ScreenPointToRay(screenPos);
                Vector3 spread = UnityEngine.Random.insideUnitSphere * cfg.spreadRadius;
                spread.z = 0f;
                ray.origin += spread;

                if (Physics.SphereCast(ray, hitRadius, out RaycastHit hit, 100f, enemyLayer))
                {
                    EnemyUnit enemy = hit.collider.GetComponentInParent<EnemyUnit>();
                    if (enemy != null)
                    {
                        enemy.TakeDamage(damage);
                    }
                }
            }

            if (CurrentAmmo <= 0)
            {
                StartCoroutine(ReloadRoutine());
            }
        }

        private void OnReloadPerformed(InputAction.CallbackContext ctx)
        {
            if (roundController != null && !roundController.IsRoundActive) return;
            if (!IsReloading && CurrentAmmo < GameManager.Instance.GetEffectiveMagazine())
            {
                StartCoroutine(ReloadRoutine());
            }
        }

        private IEnumerator ReloadRoutine()
        {
            IsReloading = true;
            NotifyAmmo();
            yield return new WaitForSeconds(reloadDuration);
            CurrentAmmo = GameManager.Instance.GetEffectiveMagazine();
            IsReloading = false;
            NotifyAmmo();
        }

        private void NotifyAmmo()
        {
            int maxAmmo = GameManager.Instance.GetEffectiveMagazine();
            OnAmmoChanged?.Invoke(CurrentAmmo, maxAmmo, IsReloading);
        }
    }
}
