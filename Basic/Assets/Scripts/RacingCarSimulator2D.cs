using UnityEngine;
using UnityEngine.InputSystem;

public class RacingCarSimulator2D : MonoBehaviour
{
    [Header("조작 모드 설정")]
    [Tooltip("체크하면 플레이어가 Unity New Input System(InputAction)으로 직접 조작하고, 해제하면 AI 시뮬레이터로 주행합니다.")]
    public bool isPlayerControlled = false;

    [Header("New Input System 액션 설정")]
    [Tooltip("이동(가속/감속/조향) 2D Vector 액션. 비워두면 Start에서 WASD/방향키/게임패드 스틱 바인딩이 자동 생성됩니다.")]
    public InputAction moveAction;

    [Tooltip("드리프트 Button 액션. 비워두면 Start에서 Space/LeftShift/게임패드 버튼 바인딩이 자동 생성됩니다.")]
    public InputAction driftAction;

    [Header("자동차 데이터 에셋 (ScriptableObject)")]
    [Tooltip("차량별 고유 스탯이 저장된 RacingCarData 에셋")]
    public RacingCarData carData;

    [Header("2D 트랙 벽 감지 설정 (AI 모드용)")]
    [Tooltip("트랙 벽이 속한 레이어 (벽 콜라이더 감지용)")]
    public LayerMask wallLayer = ~0;

    [Header("실시간 시뮬레이션 상태 (읽기 전용 확인용)")]
    public float currentSpeed = 0f;
    public float currentFuel = 0f;
    public bool isDrifting = false;
    public int completedLaps = 0;
    public bool isFinished = false;

    // 런타임에 적용할 시작 스탯 캐싱 변수
    private float acceleration;
    private float maxSpeed;
    private float turnSpeed;
    private float maxFuel;
    private float driftAbility;
    private float startingHeadStart;
    private int targetLaps;

    // 각도 누적 방식의 트랙 주회(바퀴 수) 계산용 변수
    private float previousAngle;
    private float accumulatedAngle;

    void Start()
    {
        // 1. New Input System InputAction 바인딩 자동 초기화 및 활성화 (Start 함수 내부 처리)
        if (moveAction == null || moveAction.bindings.Count == 0)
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
            moveAction.AddBinding("<Gamepad>/leftStick");
        }

        if (driftAction == null || driftAction.bindings.Count == 0)
        {
            driftAction = new InputAction("Drift", InputActionType.Button);
            driftAction.AddBinding("<Keyboard>/space");
            driftAction.AddBinding("<Keyboard>/leftShift");
            driftAction.AddBinding("<Gamepad>/buttonSouth");
        }

        if (!moveAction.enabled) moveAction.Enable();
        if (!driftAction.enabled) driftAction.Enable();

        // 2. ScriptableObject에서 차량 고유 스탯 불러오기
        if (carData != null)
        {
            acceleration = carData.acceleration;
            maxSpeed = carData.maxSpeed;
            turnSpeed = carData.turnSpeed;
            maxFuel = carData.maxFuel;
            driftAbility = carData.driftAbility;
            startingHeadStart = carData.startingHeadStart;
            targetLaps = Mathf.Max(1, carData.targetLaps);
        }
        else
        {
            acceleration = 10f;
            maxSpeed = 20f;
            turnSpeed = 120f;
            maxFuel = 100f;
            driftAbility = 0.5f;
            startingHeadStart = 0f;
            targetLaps = 3;
        }

        // 3. 시작할 때 연료 게이지 및 초기 주행/완주 상태 초기화
        currentFuel = maxFuel;
        currentSpeed = 0f;
        isDrifting = false;
        completedLaps = 0;
        isFinished = false;

        // 4. 출발선 위치 보정 (다른 차보다 앞에서 시작하는 스탯 적용)
        if (startingHeadStart != 0f)
        {
            transform.position += transform.up * startingHeadStart;
        }

        // 5. 트랙 중심(0,0) 기준 초기 각도 기록
        previousAngle = Mathf.Atan2(transform.position.y, transform.position.x) * Mathf.Rad2Deg;
        accumulatedAngle = (previousAngle >= 0f) ? previousAngle : (previousAngle + 360f);
        if (accumulatedAngle > 180f) accumulatedAngle -= 360f;
    }

    void Update()
    {
        float dt = Time.deltaTime;

        // 1. 3바퀴(목표 바퀴 수) 완주 시 부드럽게 감속하여 완전 정지
        if (isFinished)
        {
            isDrifting = false;
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, acceleration * 1.5f * dt);
            transform.position += transform.up * currentSpeed * dt;
            return;
        }

        // 2. 연료 소모 및 연료 고갈 시 감속 처리
        if (currentFuel <= 0f)
        {
            currentFuel = 0f;
            isDrifting = false;
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, acceleration * 0.5f * dt);
            transform.position += transform.up * currentSpeed * dt;
            return;
        }

        float throttleInput = 0f;
        float steerDirection = 0f;
        bool wantDrift = false;

        if (isPlayerControlled)
        {
            // [New Input System 플레이어 직접 조작 모드]
            if (moveAction != null && !moveAction.enabled) moveAction.Enable();
            if (driftAction != null && !driftAction.enabled) driftAction.Enable();

            Vector2 moveInput = (moveAction != null) ? moveAction.ReadValue<Vector2>() : Vector2.zero;
            throttleInput = moveInput.y;
            steerDirection = -moveInput.x; // 2D Z축 회전: 좌회전(+), 우회전(-)
            wantDrift = (driftAction != null) && driftAction.IsPressed();
        }
        else
        {
            // [AI 자율 주행 시뮬레이터 모드] 전방/좌우 2D 레이캐스트 벽 감지
            throttleInput = 1f;
            float sensorLength = 8f;
            Vector2 origin = transform.position;
            Vector2 forwardDir = transform.up;
            Vector2 leftDir = Quaternion.Euler(0f, 0f, 30f) * forwardDir;
            Vector2 rightDir = Quaternion.Euler(0f, 0f, -30f) * forwardDir;

            RaycastHit2D hitCenter = Physics2D.Raycast(origin, forwardDir, sensorLength, wallLayer);
            RaycastHit2D hitLeft = Physics2D.Raycast(origin, leftDir, sensorLength * 0.8f, wallLayer);
            RaycastHit2D hitRight = Physics2D.Raycast(origin, rightDir, sensorLength * 0.8f, wallLayer);

            if (hitCenter.collider != null || hitLeft.collider != null || hitRight.collider != null)
            {
                if (hitLeft.collider != null && hitRight.collider == null)
                    steerDirection = -1f; // 우회전
                else if (hitRight.collider != null && hitLeft.collider == null)
                    steerDirection = 1f;  // 좌회전
                else
                    steerDirection = -1f; // 정면 감지 시 기본 우회전
            }

            wantDrift = (Mathf.Abs(steerDirection) > 0.1f && currentSpeed > maxSpeed * 0.6f);
        }

        // 연료 소모 계산
        float speedRatioForFuel = Mathf.Abs(currentSpeed) / Mathf.Max(1f, maxSpeed);
        float fuelConsumption = (0.2f + speedRatioForFuel * 2.5f) * (1.2f - driftAbility * 0.3f);
        currentFuel -= fuelConsumption * dt;

        // 3. 드리프트 판정 및 목표 속도/회전력 계산
        if (wantDrift && Mathf.Abs(steerDirection) > 0.1f && currentSpeed > maxSpeed * 0.45f)
        {
            isDrifting = true;
        }
        else
        {
            isDrifting = false;
        }

        float effectiveTurnSpeed = turnSpeed;
        float targetSpeed = 0f;

        if (throttleInput > 0.01f)
        {
            targetSpeed = maxSpeed * throttleInput;
        }
        else if (throttleInput < -0.01f)
        {
            targetSpeed = (maxSpeed * 0.4f) * throttleInput;
        }
        else
        {
            targetSpeed = 0f;
        }

        if (isDrifting)
        {
            effectiveTurnSpeed = turnSpeed * (1f + driftAbility * 0.5f);
            if (targetSpeed > 0f)
                targetSpeed *= (0.65f + driftAbility * 0.3f);
        }
        else if (!isPlayerControlled && Mathf.Abs(steerDirection) > 0.1f)
        {
            targetSpeed *= 0.8f;
        }

        // 4. 속도 및 Z축 회전 각도 업데이트
        float currentAccel = (Mathf.Abs(throttleInput) > 0.01f) ? acceleration : (acceleration * 0.6f);
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, currentAccel * dt);

        if (Mathf.Abs(steerDirection) > 0.01f && Mathf.Abs(currentSpeed) > 0.5f)
        {
            float speedTurnFactor = Mathf.Clamp01(Mathf.Abs(currentSpeed) / 3f);
            float reverseSign = (currentSpeed >= 0f) ? 1f : -1f;
            float rotationAmount = steerDirection * reverseSign * effectiveTurnSpeed * speedTurnFactor * dt;
            transform.Rotate(0f, 0f, rotationAmount);
        }

        // 5. 2D 전진/후진 이동 적용
        transform.position += transform.up * currentSpeed * dt;

        // 6. 플레이어 차량 벽 충돌 밀어내기 보정
        if (isPlayerControlled)
        {
            Collider2D hitWall = Physics2D.OverlapCircle(transform.position, 0.45f, wallLayer);
            if (hitWall != null)
            {
                Vector2 closestPoint = hitWall.ClosestPoint(transform.position);
                Vector2 pushDir = ((Vector2)transform.position - closestPoint).normalized;
                if (pushDir == Vector2.zero) pushDir = -transform.up;
                transform.position += (Vector3)(pushDir * 0.15f);
                currentSpeed *= 0.85f;
            }
        }

        // 7. 트랙 중심(0,0) 기준 회전 각도 누적으로 바퀴 수(Lap) 계산
        float currentAngle = Mathf.Atan2(transform.position.y, transform.position.x) * Mathf.Rad2Deg;
        float deltaAngle = Mathf.DeltaAngle(previousAngle, currentAngle);
        accumulatedAngle += deltaAngle;
        previousAngle = currentAngle;

        completedLaps = Mathf.FloorToInt(Mathf.Abs(accumulatedAngle) / 360f);

        if (completedLaps >= targetLaps)
        {
            completedLaps = targetLaps;
            isFinished = true;
        }
    }
}
