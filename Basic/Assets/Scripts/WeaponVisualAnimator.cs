using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace WeaponClicker
{
    public class WeaponVisualAnimator
    {
        private RectTransform weaponRoot;
        private Image bladeImage;
        private Image glowImage;
        private TMP_Text levelBadgeText;

        private float animTimer;
        private float animDuration = 0.35f;
        private int lastResultType; // 0: None, 1: Success, -1: Fail, 2: Protected

        private Vector2 basePosition;
        private Vector3 baseScale = Vector3.one;

        public void Bind(RectTransform root, Image blade, Image glow, TMP_Text badge)
        {
            weaponRoot = root;
            bladeImage = blade;
            glowImage = glow;
            levelBadgeText = badge;

            if (weaponRoot != null)
            {
                basePosition = weaponRoot.anchoredPosition;
                baseScale = weaponRoot.localScale;
            }
            animTimer = 0f;
        }

        public void PlayEnhanceMotion(int resultType, int currentLevel)
        {
            lastResultType = resultType;
            animTimer = animDuration;
            UpdateWeaponAppearance(currentLevel);
        }

        public void UpdateWeaponAppearance(int level)
        {
            if (levelBadgeText != null)
            {
                levelBadgeText.text = $"+{level}";
            }

            if (bladeImage == null) return;

            // 강화 등급에 따른 무기 색상 진화
            Color tierColor = level switch
            {
                0 => new Color(0.75f, 0.75f, 0.78f, 1f),      // 기본 철검
                <= 2 => new Color(0.45f, 0.85f, 0.55f, 1f),   // +1~2 에메랄드빛
                <= 4 => new Color(0.35f, 0.70f, 1.00f, 1f),   // +3~4 푸른 마력
                <= 6 => new Color(0.80f, 0.45f, 1.00f, 1f),   // +5~6 영웅 보라빛
                <= 8 => new Color(1.00f, 0.75f, 0.20f, 1f),   // +7~8 전설 황금빛
                _ => new Color(1.00f, 0.30f, 0.30f, 1f)       // +9 이상 신화 붉은빛
            };

            bladeImage.color = tierColor;

            if (glowImage != null)
            {
                Color gColor = tierColor;
                gColor.a = level == 0 ? 0.08f : Mathf.Clamp(0.15f + level * 0.06f, 0.15f, 0.65f);
                glowImage.color = gColor;
            }
        }

        public void Tick(float deltaTime, int currentLevel)
        {
            if (weaponRoot == null) return;

            // 1. 강화 직후 타격/성공/실패 모션 재생 중일 때
            if (animTimer > 0f)
            {
                animTimer -= deltaTime;
                float t = 1f - Mathf.Clamp01(animTimer / animDuration);

                if (lastResultType == 1) // 성공: 묵직하게 내려친 뒤 크게 튀어오르며 회전 스윙
                {
                    float punch = Mathf.Sin(t * Mathf.PI) * 0.38f;
                    float swingAngle = Mathf.Sin(t * Mathf.PI * 2f) * 18f * (1f - t);
                    weaponRoot.localScale = baseScale * (1f + punch);
                    weaponRoot.localRotation = Quaternion.Euler(0f, 0f, swingAngle);
                    weaponRoot.anchoredPosition = basePosition + new Vector2(0f, Mathf.Sin(t * Mathf.PI) * 28f);
                }
                else if (lastResultType == -1) // 실패(초기화): 좌우 격렬한 진동 + 위축
                {
                    float shakeX = Mathf.Sin(t * 45f) * 24f * (1f - t);
                    float shrink = 1f - Mathf.Sin(t * Mathf.PI) * 0.22f;
                    weaponRoot.localScale = baseScale * shrink;
                    weaponRoot.localRotation = Quaternion.Euler(0f, 0f, shakeX * 0.5f);
                    weaponRoot.anchoredPosition = basePosition + new Vector2(shakeX, 0f);
                }
                else if (lastResultType == 2) // 파괴방지권 방어: 튕겨내는 반동 모션
                {
                    float bounce = Mathf.Sin(t * Mathf.PI * 2f) * 12f * (1f - t);
                    weaponRoot.localScale = baseScale * (1f + Mathf.Sin(t * Mathf.PI) * 0.15f);
                    weaponRoot.localRotation = Quaternion.Euler(0f, 0f, bounce);
                    weaponRoot.anchoredPosition = basePosition;
                }

                if (animTimer <= 0f)
                {
                    weaponRoot.localScale = baseScale;
                    weaponRoot.localRotation = Quaternion.identity;
                    weaponRoot.anchoredPosition = basePosition;
                }
                return;
            }

            // 2. 평상시 대기(Idle) 부유 모션 (고강일수록 살짝 빠르게 빛나며 부유)
            float hoverSpeed = 2.2f + currentLevel * 0.25f;
            float hoverOffset = Mathf.Sin(Time.time * hoverSpeed) * 8f;
            weaponRoot.anchoredPosition = basePosition + new Vector2(0f, hoverOffset);
            weaponRoot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 1.5f) * 3f);

            if (glowImage != null && currentLevel > 0)
            {
                float pulse = 1f + Mathf.Sin(Time.time * 4f) * 0.08f;
                glowImage.rectTransform.localScale = Vector3.one * pulse;
            }
        }
    }
}
