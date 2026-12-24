using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class SkyFlightController : MonoBehaviour
{
    [Header("비행 조작 설정")]
    [SerializeField] private float baseForwardSpeed = 8.0f;
    [SerializeField] private float boostMultiplier = 1.55f;
    [SerializeField] private float brakeMultiplier = 0.65f;
    [SerializeField] private float verticalSpeed = 7.0f;
    [SerializeField] private float tiltAngle = 24f;
    [SerializeField] private float minY = -4.1f;
    [SerializeField] private float maxY = 4.1f;
    [SerializeField] private float goalDistance = 125f;

    [Header("카메라 추적 설정")]
    [SerializeField] private Transform targetCamera;
    [SerializeField] private float cameraOffsetX = 4.5f;

    private Rigidbody2D _rb;
    private Vector3 _startPosition;
    private bool _isGameOver;
    private bool _isCleared;
    private float _verticalInput;
    private float _horizontalInput;
    private int _starScore;
    private float _shakeTimer;

    public void Setup(Transform cam, float goalX)
    {
        targetCamera = cam;
        goalDistance = goalX;
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.bodyType = RigidbodyType2D.Kinematic;
        _rb.gravityScale = 0f;
        _rb.freezeRotation = true;

        _startPosition = transform.position;
        transform.rotation = Quaternion.identity;
    }

    private void Start()
    {
        if (targetCamera == null && Camera.main != null)
            targetCamera = Camera.main.transform;
    }

    private void Update()
    {
        if (_shakeTimer > 0f)
            _shakeTimer -= Time.deltaTime;

        if (_isGameOver || _isCleared)
        {
            if (IsRestartPressed())
            {
                RestartGame();
            }
            return;
        }

        ReadInputs(out _horizontalInput, out _verticalInput);

        // 기체 루트는 0도(오른쪽이 정면) 기준이므로 상하 입력에 따라 Z축만 기울임
        Quaternion targetRot = Quaternion.Euler(0f, 0f, _verticalInput * tiltAngle);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, Time.deltaTime * 12f);
    }

    private bool IsRestartPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
            return Keyboard.current.rKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame;
        return false;
#else
        return Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Space);
#endif
    }

    private void ReadInputs(out float h, out float v)
    {
        h = 0f;
        v = 0f;
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) v += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) v -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed || Keyboard.current.leftShiftKey.isPressed) h += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) h -= 1f;
        }
#else
        v = Input.GetAxisRaw("Vertical");
        h = Input.GetAxisRaw("Horizontal");
        if (Input.GetKey(KeyCode.LeftShift)) h = 1f;
#endif
        v = Mathf.Clamp(v, -1f, 1f);
        h = Mathf.Clamp(h, -1f, 1f);
    }

    private void FixedUpdate()
    {
        if (_isGameOver || _isCleared)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        float currentSpeed = baseForwardSpeed;
        if (_horizontalInput > 0.1f) currentSpeed *= boostMultiplier;
        else if (_horizontalInput < -0.1f) currentSpeed *= brakeMultiplier;

        // 오직 월드 X축으로 전진, W/S로만 월드 Y축 상하 이동
        Vector3 pos = transform.position;
        pos.x += currentSpeed * Time.fixedDeltaTime;
        pos.y = Mathf.Clamp(pos.y + (_verticalInput * verticalSpeed * Time.fixedDeltaTime), minY, maxY);
        transform.position = pos;
    }

    private void LateUpdate()
    {
        if (targetCamera == null) return;

        Vector3 shakeOffset = Vector3.zero;
        if (_shakeTimer > 0f)
        {
            shakeOffset = (Vector3)Random.insideUnitCircle * 0.25f;
        }

        // 카메라는 Y=0 고정, 플레이어의 X 좌표만 추적하여 가로 스크롤 느낌을 명확히 전달
        targetCamera.position = new Vector3(
            transform.position.x + cameraOffsetX + shakeOffset.x,
            shakeOffset.y,
            targetCamera.position.z
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isGameOver || _isCleared) return;

        if (other.CompareTag("Obstacle"))
        {
            _isGameOver = true;
            _shakeTimer = 0.35f;
        }
        else if (other.CompareTag("Finish"))
        {
            _isCleared = true;
        }
        else if (other.CompareTag("Collectible"))
        {
            _starScore += 100;
            other.gameObject.SetActive(false);
        }
    }

    private void RestartGame()
    {
        transform.position = _startPosition;
        transform.rotation = Quaternion.identity;
        _isGameOver = false;
        _isCleared = false;
        _starScore = 0;

        GameObject world = GameObject.Find("2D_Sky_Game_World");
        if (world != null)
        {
            foreach (Transform t in world.GetComponentsInChildren<Transform>(true))
            {
                if (t.CompareTag("Collectible"))
                    t.gameObject.SetActive(true);
            }
        }
    }

    private void OnGUI()
    {
        GUIStyle hudStyle = new GUIStyle(GUI.skin.box);
        hudStyle.fontSize = 15;
        hudStyle.alignment = TextAnchor.MiddleLeft;
        hudStyle.normal.textColor = Color.white;

        float progress = Mathf.Clamp01(transform.position.x / goalDistance) * 100f;
        GUI.Box(new Rect(15, 15, 430, 52),
            $"  진행률: {progress:F0}% ({transform.position.x:F0}m / {goalDistance:F0}m)   |   별 점수: {_starScore} pts\n" +
            "  조작: W/S (상하 비행) · D/Shift (가속) · A (감속)", hudStyle);

        GUIStyle popupStyle = new GUIStyle(GUI.skin.box);
        popupStyle.fontSize = 22;
        popupStyle.alignment = TextAnchor.MiddleCenter;
        popupStyle.normal.textColor = Color.white;

        if (_isGameOver)
        {
            GUI.Box(new Rect(Screen.width * 0.5f - 200, Screen.height * 0.5f - 55, 400, 110),
                $"폭풍 장애물과 충돌했습니다! (점수: {_starScore})\n[R] 또는 [Space] 키로 재시작", popupStyle);
        }
        else if (_isCleared)
        {
            GUI.Box(new Rect(Screen.width * 0.5f - 200, Screen.height * 0.5f - 55, 400, 110),
                $"천공 성역 완주 성공! 최종 점수: {_starScore}\n[R] 또는 [Space] 키로 다시 플레이", popupStyle);
        }
    }
}
