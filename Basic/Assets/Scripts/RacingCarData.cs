using UnityEngine;

[CreateAssetMenu(fileName = "NewRacingCarData", menuName = "Racing Simulator/2D Racing Car Data")]
public class RacingCarData : ScriptableObject
{
    [Header("자동차 고유 스탯")]
    [Tooltip("초당 가속력")]
    public float acceleration = 10f;

    [Tooltip("최고 속도")]
    public float maxSpeed = 20f;

    [Tooltip("회전 속도 (초당 각도)")]
    public float turnSpeed = 120f;

    [Tooltip("시작 연료량 및 최대 연료 게이지")]
    public float maxFuel = 100f;

    [Tooltip("드리프트 능력 (0.0 ~ 1.0, 높을수록 코너링 시 속도 유지 및 회전 보정 우수)")]
    [Range(0f, 1f)]
    public float driftAbility = 0.5f;

    [Header("출발선 및 레이스 설정")]
    [Tooltip("기준 출발선 대비 앞서는 거리 (2D 유닛 단위, 차량의 위쪽(transform.up) 방향 기준)")]
    public float startingHeadStart = 0f;

    [Tooltip("완주 목표 바퀴 수")]
    public int targetLaps = 3;
}
