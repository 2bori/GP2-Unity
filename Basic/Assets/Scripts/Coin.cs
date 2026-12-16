using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("플레이어 설정")]
    [Tooltip("플레이어 오브젝트의 Transform (비워두면 'Player' 태그로 자동 탐색)")]
    public Transform player;

    [Header("회전 설정 (가까워질수록 회전)")]
    [Tooltip("회전이 시작되는 최대 거리")]
    public float rotateStartDistance = 5.0f;
    [Tooltip("초당 회전 속도 (도/초)")]
    public float rotationSpeed = 180.0f;
    [Tooltip("회전 축")]
    public Vector3 rotationAxis = Vector3.up;

    [Header("크기 설정 (멀어질수록 작아짐)")]
    [Tooltip("원래 크기를 유지하는 기준 거리")]
    public float normalScaleDistance = 2.0f;
    [Tooltip("최소 크기가 되는 최대 거리")]
    public float minScaleDistance = 10.0f;
    [Tooltip("거리가 멀어졌을 때의 최소 크기 비율 (0 ~ 1)")]
    [Range(0f, 1f)]
    public float minScaleRatio = 0.2f;
    [Tooltip("크기 변화 부드러움 정도")]
    public float scaleSmoothSpeed = 5.0f;

    private Vector3 initialScale;

    void Start()
    {
        initialScale = transform.localScale;

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // 1. 플레이어가 일정 거리 이내로 가까이 오면 회전
        if (distance <= rotateStartDistance)
        {
            transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
        }

        // 2. 플레이어가 멀어질수록 크기 축소
        float t = Mathf.InverseLerp(normalScaleDistance, minScaleDistance, distance);
        float targetRatio = Mathf.Lerp(1.0f, minScaleRatio, t);
        Vector3 targetScale = initialScale * targetRatio;

        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * scaleSmoothSpeed);
    }

    // 에디터 씬 뷰에서 거리 범위를 시각적으로 확인하기 위한 기즈모
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rotateStartDistance);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, normalScaleDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, minScaleDistance);
    }
}
