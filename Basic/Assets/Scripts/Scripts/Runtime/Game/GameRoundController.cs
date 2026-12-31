using System;
using UnityEngine;

namespace ClickShooterGame
{
    /// <summary>
    /// [GameScene 전용] 라운드 제한 시간 카운트다운과 종료 시 ResultScene 전환만 담당합니다.
    /// </summary>
    public class GameRoundController : MonoBehaviour
    {
        public float RemainingTime { get; private set; }
        public bool IsRoundActive { get; private set; }

        public event Action<float> OnTimeUpdated;

        private void Awake()
        {
            GameManager.EnsureInstance();
        }

        private void Start()
        {
            RemainingTime = GameManager.Instance.roundDuration;
            IsRoundActive = true;
            OnTimeUpdated?.Invoke(RemainingTime);
        }

        private void Update()
        {
            if (!IsRoundActive) return;

            RemainingTime -= Time.deltaTime;
            if (RemainingTime <= 0f)
            {
                RemainingTime = 0f;
                IsRoundActive = false;
                OnTimeUpdated?.Invoke(RemainingTime);
                GameManager.Instance.CompleteRoundAndGoResult();
                return;
            }

            OnTimeUpdated?.Invoke(RemainingTime);
        }
    }
}
