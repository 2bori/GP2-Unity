using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class VerticalShooterJuiceManager : MonoBehaviour
{
    public static VerticalShooterJuiceManager Instance { get; private set; }

    private Camera mainCam;
    private Vector3 camBasePos;
    private float shakeTimer = 0f;
    private float shakeDuration = 0f;
    private float shakeMagnitude = 0f;

    private Coroutine hitStopRoutine;
    private Coroutine flashRoutine;
    private Image damageFlashOverlay;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        mainCam = Camera.main;
        if (mainCam != null)
            camBasePos = mainCam.transform.position;
    }

    private void LateUpdate()
    {
        if (mainCam == null) mainCam = Camera.main;
        if (mainCam == null) return;

        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(shakeTimer / Mathf.Max(0.001f, shakeDuration));
            float currentMag = shakeMagnitude * progress;
            Vector2 offset = Random.insideUnitCircle * currentMag;
            mainCam.transform.position = new Vector3(camBasePos.x + offset.x, camBasePos.y + offset.y, camBasePos.z);
        }
        else
        {
            mainCam.transform.position = camBasePos;
        }
    }

    public void TriggerCameraShake(float duration, float magnitude)
    {
        if (magnitude >= shakeMagnitude * (shakeTimer / Mathf.Max(0.001f, shakeDuration)))
        {
            shakeDuration = duration;
            shakeTimer = duration;
            shakeMagnitude = magnitude;
        }
    }

    public void TriggerHitStop(float duration, float timeScale = 0.05f)
    {
        if (hitStopRoutine != null) StopCoroutine(hitStopRoutine);
        hitStopRoutine = StartCoroutine(HitStopCoroutine(duration, timeScale));
    }

    private IEnumerator HitStopCoroutine(float duration, float timeScale)
    {
        Time.timeScale = timeScale;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;
        hitStopRoutine = null;
    }

    public void FlashScreen(Color color, float duration)
    {
        EnsureOverlay();
        if (damageFlashOverlay == null) return;

        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(ScreenFlashCoroutine(color, duration));
    }

    private IEnumerator ScreenFlashCoroutine(Color color, float duration)
    {
        damageFlashOverlay.gameObject.SetActive(true);
        damageFlashOverlay.color = color;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.001f, duration));
            Color c = color;
            c.a = Mathf.Lerp(color.a, 0f, t);
            damageFlashOverlay.color = c;
            yield return null;
        }

        damageFlashOverlay.gameObject.SetActive(false);
        flashRoutine = null;
    }

    public void PunchScale(Transform target, Vector3 punchAmount, float duration)
    {
        if (target != null && target.gameObject.activeInHierarchy)
            StartCoroutine(PunchScaleCoroutine(target, punchAmount, duration));
    }

    private IEnumerator PunchScaleCoroutine(Transform target, Vector3 punchAmount, float duration)
    {
        Vector3 baseScale = target.localScale;
        float half = duration * 0.4f;
        float elapsed = 0f;

        while (elapsed < half && target != null)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.001f, half));
            target.localScale = Vector3.Lerp(baseScale, baseScale + punchAmount, t);
            yield return null;
        }

        float rest = duration - half;
        elapsed = 0f;
        while (elapsed < rest && target != null)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.001f, rest));
            target.localScale = Vector3.Lerp(baseScale + punchAmount, baseScale, t);
            yield return null;
        }

        if (target != null)
            target.localScale = baseScale;
    }

    public void SpawnFloatingText(Vector3 worldPos, string text, Color color, float fontSize = 32f)
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null || mainCam == null) return;

        GameObject go = new GameObject("FloatingDamageText");
        go.transform.SetParent(canvas.transform, false);

        RectTransform rt = go.AddComponent<RectTransform>();
        Vector3 screenPos = mainCam.WorldToScreenPoint(worldPos);
        rt.position = screenPos;
        rt.sizeDelta = new Vector2(260f, 60f);

        TMPro.TextMeshProUGUI tmp = go.AddComponent<TMPro.TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = TMPro.FontStyles.Bold;
        tmp.alignment = TMPro.TextAlignmentOptions.Center;
        tmp.color = color;
        tmp.raycastTarget = false;

        StartCoroutine(AnimateFloatingText(rt, tmp));
    }

    private IEnumerator AnimateFloatingText(RectTransform rt, TMPro.TextMeshProUGUI tmp)
    {
        float duration = 0.65f;
        float elapsed = 0f;
        Vector3 startPos = rt.position;
        Vector3 drift = new Vector3(Random.Range(-22f, 22f), 68f, 0f);
        Color startColor = tmp.color;

        while (elapsed < duration && rt != null)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float easeOut = 1f - Mathf.Pow(1f - t, 3f);

            rt.position = startPos + drift * easeOut;
            float scale = t < 0.2f ? Mathf.Lerp(0.6f, 1.2f, t / 0.2f) : Mathf.Lerp(1.2f, 0.9f, (t - 0.2f) / 0.8f);
            rt.localScale = Vector3.one * scale;

            Color c = startColor;
            c.a = Mathf.Lerp(1f, 0f, Mathf.Pow(t, 1.5f));
            tmp.color = c;

            yield return null;
        }

        if (rt != null) Destroy(rt.gameObject);
    }

    private void EnsureOverlay()
    {
        if (damageFlashOverlay != null) return;

        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        GameObject go = new GameObject("JuiceScreenFlashOverlay");
        go.transform.SetParent(canvas.transform, false);
        go.transform.SetAsLastSibling();

        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        damageFlashOverlay = go.AddComponent<Image>();
        damageFlashOverlay.raycastTarget = false;
        damageFlashOverlay.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
