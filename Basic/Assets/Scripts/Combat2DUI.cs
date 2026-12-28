using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Combat2DHealthBar : MonoBehaviour
{
    private Transform target;
    private Vector3 offset;
    private Transform fillBar;
    private Color fullColor;

    public static Combat2DHealthBar AttachTo(Transform targetTransform, Vector3 localOffset, Color barColor)
    {
        GameObject root = new GameObject("HealthBar2D");
        root.transform.SetParent(targetTransform);
        root.transform.localPosition = localOffset;

        Sprite sqSprite = GetSquareSprite();

        // 배경 바 (검정)
        GameObject bg = new GameObject("BG");
        bg.transform.SetParent(root.transform);
        bg.transform.localPosition = Vector3.zero;
        bg.transform.localScale = new Vector3(1.24f, 0.18f, 1f);
        SpriteRenderer bgSr = bg.AddComponent<SpriteRenderer>();
        bgSr.sprite = sqSprite;
        bgSr.color = new Color(0.08f, 0.08f, 0.10f, 0.85f);
        bgSr.sortingOrder = 50;

        // 체력 게이지 바 (좌측 정렬 피벗)
        GameObject fillPivot = new GameObject("FillPivot");
        fillPivot.transform.SetParent(root.transform);
        fillPivot.transform.localPosition = new Vector3(-0.6f, 0f, 0f);

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillPivot.transform);
        fill.transform.localPosition = new Vector3(0.6f, 0f, 0f);
        fill.transform.localScale = new Vector3(1.2f, 0.13f, 1f);
        SpriteRenderer fillSr = fill.AddComponent<SpriteRenderer>();
        fillSr.sprite = sqSprite;
        fillSr.color = barColor;
        fillSr.sortingOrder = 51;

        Combat2DHealthBar hb = root.AddComponent<Combat2DHealthBar>();
        hb.target = targetTransform;
        hb.offset = localOffset;
        hb.fillBar = fillPivot.transform;
        hb.fullColor = barColor;
        return hb;
    }

    public void UpdateRatio(int current, int max)
    {
        if (fillBar == null || max <= 0) return;
        float ratio = Mathf.Clamp01((float)current / max);
        fillBar.localScale = new Vector3(ratio, 1f, 1f);
    }

    private void LateUpdate()
    {
        // 부모 캐릭터가 좌우 반전(scale.x = -1)되어도 체력바가 뒤집히지 않도록 보정
        if (target != null)
        {
            float parentSign = target.localScale.x < 0f ? -1f : 1f;
            transform.localScale = new Vector3(parentSign, 1f, 1f);
        }
    }

    private static Sprite cachedSq;
    private static Sprite GetSquareSprite()
    {
        if (cachedSq == null)
        {
            Texture2D tex = new Texture2D(16, 16);
            Color[] cols = new Color[256];
            for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
            tex.SetPixels(cols);
            tex.Apply();
            cachedSq = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
        }
        return cachedSq;
    }
}

public class DamagePopup2D : MonoBehaviour
{
    public static void Spawn(Vector3 worldPos, int damage, Color textColor, string prefix = "")
    {
        GameObject popupObj = new GameObject("DamagePopup2D");
        popupObj.transform.position = worldPos + new Vector3(Random.Range(-0.25f, 0.25f), 0.2f, 0f);

        Canvas canvas = popupObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 100;

        RectTransform rt = popupObj.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(300f, 100f);
        rt.localScale = Vector3.one * 0.012f;

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(popupObj.transform, false);
        Text txt = textObj.AddComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (txt.font == null) txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        txt.text = $"{prefix}-{damage}";
        txt.fontSize = 44;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = textColor;

        Outline outline = textObj.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(2f, -2f);

        RectTransform textRt = textObj.GetComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = Vector2.zero;
        textRt.offsetMax = Vector2.zero;

        DamagePopup2D popup = popupObj.AddComponent<DamagePopup2D>();
        popup.StartCoroutine(popup.AnimateRoutine(txt));
    }

    private IEnumerator AnimateRoutine(Text txt)
    {
        float duration = 0.75f;
        float elapsed = 0f;
        Vector3 startPos = transform.position;
        Color startColor = txt.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            // 위로 부드럽게 떠오르며 페이드아웃
            transform.position = startPos + Vector3.up * (1.1f * (1f - Mathf.Pow(1f - t, 2f)));
            Color c = startColor;
            c.a = 1f - t;
            txt.color = c;

            yield return null;
        }

        Destroy(gameObject);
    }
}
