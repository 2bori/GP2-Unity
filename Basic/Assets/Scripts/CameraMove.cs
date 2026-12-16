using UnityEngine;
using System.Collections;

public class CameraMove : MonoBehaviour
{
    [Header("이동 목표 설정")]
    [Tooltip("목표 X, Y 좌표")]
    public Vector2 targetPosition = new Vector2(5f, 3f);

    [Header("시간 및 방식 설정")]
    [Tooltip("목표 지점까지 이동하는 데 걸리는 시간 (초)")]
    public float moveDuration = 2.0f;
    [Tooltip("게임 시작 시 자동으로 이동할지 여부")]
    public bool moveOnStart = true;
    [Tooltip("부드러운 가감속(SmoothStep) 적용 여부")]
    public bool useSmoothStep = true;

    private Coroutine moveCoroutine;

    void Start()
    {
        if (moveOnStart)
        {
            StartMove(targetPosition, moveDuration);
        }
    }

    /// <summary>
    /// 인스펙터에 설정된 목표와 시간으로 이동을 시작합니다.
    /// </summary>
    public void StartMove()
    {
        StartMove(targetPosition, moveDuration);
    }

    /// <summary>
    /// 지정한 X, Y 좌표로 일정 시간 동안 카메라를 이동시킵니다. (Z 좌표는 유지)
    /// </summary>
    public void StartMove(Vector2 newTargetXY, float duration)
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }
        moveCoroutine = StartCoroutine(MoveRoutine(newTargetXY, duration));
    }

    private IEnumerator MoveRoutine(Vector2 targetXY, float duration)
    {
        Vector3 startPos = transform.position;
        Vector3 endPos = new Vector3(targetXY.x, targetXY.y, startPos.z);

        if (duration <= 0f)
        {
            transform.position = endPos;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            if (useSmoothStep)
            {
                t = Mathf.SmoothStep(0f, 1f, t);
            }

            transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        transform.position = endPos;
        moveCoroutine = null;
    }
}
