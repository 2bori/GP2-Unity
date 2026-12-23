using UnityEngine;

[RequireComponent(typeof(Camera))]
public class RacingCameraFollow2D : MonoBehaviour
{
    [Header("추적 대상 설정")]
    [Tooltip("비워두면 Start에서 isPlayerControlled가 켜진 플레이어 차량(없으면 첫 번째 차량)을 자동으로 찾아 고정됩니다.")]
    public Transform target;

    [Header("카메라 고정 설정")]
    [Tooltip("차량 위치 기준 카메라 오프셋 (X, Y)")]
    public Vector2 positionOffset = Vector2.zero;

    [Tooltip("카메라 기본 Z축 깊이 (2D 기본값 -10)")]
    public float cameraZ = -10f;

    [Tooltip("체크하면 플레이어 차량이 회전할 때 카메라도 함께 회전합니다 (차량이 항상 화면 위쪽을 향함).")]
    public bool rotateWithCar = false;

    [Tooltip("카메라 고정 시야 크기 (Orthographic Size)")]
    public float cameraSize = 14f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = cameraSize;

        // 1. 대상이 지정되지 않았으면 플레이어 차량 자동 탐색
        if (target == null)
        {
            RacingCarSimulator2D[] cars = FindObjectsByType<RacingCarSimulator2D>(FindObjectsSortMode.None);
            foreach (RacingCarSimulator2D car in cars)
            {
                if (car.isPlayerControlled)
                {
                    target = car.transform;
                    break;
                }
            }

            // 플레이어 차량이 없으면 첫 번째 AI 시뮬레이터 차량 선택
            if (target == null && cars.Length > 0)
            {
                target = cars[0].transform;
            }
        }

        // 2. 시작 시 플레이어 차량 좌표에 카메라 즉시 고정
        if (target != null)
        {
            transform.position = new Vector3(
                target.position.x + positionOffset.x,
                target.position.y + positionOffset.y,
                cameraZ
            );

            if (rotateWithCar)
            {
                transform.rotation = Quaternion.Euler(0f, 0f, target.eulerAngles.z);
            }
        }
    }

    void Update()
    {
        // 런타임에 프리팹 등으로 플레이어 차량이 나중에 생성된 경우 자동 탐색
        if (target == null)
        {
            RacingCarSimulator2D[] cars = FindObjectsByType<RacingCarSimulator2D>(FindObjectsSortMode.None);
            foreach (RacingCarSimulator2D car in cars)
            {
                if (car.isPlayerControlled)
                {
                    target = car.transform;
                    break;
                }
            }
            if (target == null) return;
        }

        // 지연(Damping) 없이 매 프레임 플레이어 차량 위치에 1:1 고정
        if (rotateWithCar)
        {
            Vector3 rotatedOffset = target.rotation * new Vector3(positionOffset.x, positionOffset.y, 0f);
            transform.position = new Vector3(
                target.position.x + rotatedOffset.x,
                target.position.y + rotatedOffset.y,
                cameraZ
            );
            transform.rotation = Quaternion.Euler(0f, 0f, target.eulerAngles.z);
        }
        else
        {
            transform.position = new Vector3(
                target.position.x + positionOffset.x,
                target.position.y + positionOffset.y,
                cameraZ
            );
            transform.rotation = Quaternion.identity;
        }
    }
}
