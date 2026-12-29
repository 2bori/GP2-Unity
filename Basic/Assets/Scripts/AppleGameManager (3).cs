using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class AppleGameManager : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("UI References")]
    [Tooltip("DragArea의 RectTransform")]
    [SerializeField] private RectTransform dragAreaRect;

    [Tooltip("드래그 시 화면에 그려질 선택 영역 박스")]
    [SerializeField] private RectTransform selectionBoxRect;

    [Tooltip("170개의 사과가 배치된 BoardPanel의 Transform")]
    [SerializeField] private Transform boardPanel;

    [Tooltip("상단 점수 표시 TextMeshProUGUI")]
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Timer & Reset UI (비워두면 런타임에 자동 생성)")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Slider timerSlider;
    [SerializeField] private Button resetButton;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;

    [Header("Game Settings")]
    [SerializeField] private int targetSum = 10;
    [SerializeField] private float gameDuration = 120f;

    [Header("Pop & Fall Animation Settings")]
    [Tooltip("연출 지속 시간(초)")]
    [SerializeField] private float popAnimDuration = 0.85f;
    [Tooltip("위로 튀어 오르는 초기 속도")]
    [SerializeField] private float popJumpVelocity = 420f;
    [Tooltip("아래로 떨어지는 중력 가속도")]
    [SerializeField] private float popGravity = 1650f;
    [Tooltip("좌우로 흩어지는 최대 속도")]
    [SerializeField] private float popHorizontalSpread = 220f;

    private class AppleItem
    {
        public GameObject gameObject;
        public RectTransform rectTransform;
        public Image image;
        public TextMeshProUGUI numberText;
        public int value;
        public bool isCleared;
        public Color originalColor;
    }

    private List<AppleItem> apples = new List<AppleItem>();
    private List<AppleItem> selectedApples = new List<AppleItem>();
    private List<GameObject> activeFxClones = new List<GameObject>();

    private Vector2 dragStartLocalPos;
    private bool isDragging = false;
    private int currentScore = 0;
    private float remainingTime = 0f;
    private bool isGameOver = false;
    private Canvas rootCanvas;
    private Transform fxContainer;

    private void Awake()
    {
        rootCanvas = GetComponentInParent<Canvas>();
        if (rootCanvas == null) rootCanvas = FindObjectOfType<Canvas>();

        if (dragAreaRect == null)
        {
            GameObject dragObj = GameObject.Find("DragArea");
            dragAreaRect = dragObj != null ? dragObj.GetComponent<RectTransform>() : GetComponent<RectTransform>();
        }

        if (selectionBoxRect == null && dragAreaRect != null && dragAreaRect.childCount > 0)
        {
            selectionBoxRect = dragAreaRect.GetChild(0).GetComponent<RectTransform>();
        }

        if (boardPanel == null)
        {
            GameObject boardObj = GameObject.Find("BoardPanel");
            if (boardObj != null) boardPanel = boardObj.transform;
        }

        if (scoreText == null)
        {
            GameObject scoreObj = GameObject.Find("ScoreText");
            if (scoreObj != null) scoreText = scoreObj.GetComponent<TextMeshProUGUI>();
        }

        CreateFxContainer();
        CreateTimerAndResetUIIfMissing();
        EnsureUISetup();
    }

    private void Start()
    {
        if (resetButton != null)
        {
            resetButton.onClick.RemoveAllListeners();
            resetButton.onClick.AddListener(ResetGame);
        }

        ResetGame();
    }

    private void Update()
    {
        if (isGameOver) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimerUI();
            TriggerGameOver();
            return;
        }

        UpdateTimerUI();
    }

    public void ResetGame()
    {
        isGameOver = false;
        isDragging = false;
        remainingTime = gameDuration;
        currentScore = 0;

        // 진행 중인 연출 코루틴 및 복제본 정리
        StopAllCoroutines();
        CleanupAllFxClones();

        if (selectionBoxRect != null)
            selectionBoxRect.gameObject.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        InitializeBoard();
        UpdateScoreUI();
        UpdateTimerUI();
    }

    public void InitializeBoard()
    {
        apples.Clear();
        selectedApples.Clear();

        if (boardPanel == null) return;

        for (int i = 0; i < boardPanel.childCount; i++)
        {
            Transform child = boardPanel.GetChild(i);
            RectTransform rect = child.GetComponent<RectTransform>();
            Image img = child.GetComponent<Image>();
            TextMeshProUGUI tmp = child.GetComponentInChildren<TextMeshProUGUI>();

            int randomNum = Random.Range(1, 10);
            if (tmp != null) tmp.text = randomNum.ToString();

            if (img != null) img.enabled = true;
            if (tmp != null) tmp.enabled = true;

            Color baseColor = img != null ? img.color : Color.white;
            if (ColorUtility.TryParseHtmlString("#E53935", out Color defaultRed) && img != null && img.sprite != null && img.sprite.name == "Knob")
            {
                baseColor = defaultRed;
                img.color = baseColor;
            }

            apples.Add(new AppleItem
            {
                gameObject = child.gameObject,
                rectTransform = rect,
                image = img,
                numberText = tmp,
                value = randomNum,
                isCleared = false,
                originalColor = baseColor
            });
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (isGameOver || dragAreaRect == null || selectionBoxRect == null) return;

        Camera cam = GetCanvasCamera(eventData);
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(dragAreaRect, eventData.position, cam, out dragStartLocalPos))
        {
            isDragging = true;
            selectionBoxRect.gameObject.SetActive(true);
            UpdateSelectionBox(dragStartLocalPos, dragStartLocalPos);
            CheckApplesInSelection(cam);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isGameOver || !isDragging || dragAreaRect == null || selectionBoxRect == null) return;

        Camera cam = GetCanvasCamera(eventData);
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(dragAreaRect, eventData.position, cam, out Vector2 currentLocalPos))
        {
            UpdateSelectionBox(dragStartLocalPos, currentLocalPos);
            CheckApplesInSelection(cam);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isDragging) return;
        isDragging = false;

        if (selectionBoxRect != null)
            selectionBoxRect.gameObject.SetActive(false);

        if (isGameOver)
        {
            selectedApples.Clear();
            return;
        }

        int sum = 0;
        foreach (var apple in selectedApples)
        {
            sum += apple.value;
        }

        if (sum == targetSum && selectedApples.Count > 0)
        {
            for (int i = 0; i < selectedApples.Count; i++)
            {
                ClearAppleWithAnimation(selectedApples[i], i);
            }

            currentScore += selectedApples.Count;
            UpdateScoreUI();
        }
        else
        {
            foreach (var apple in selectedApples)
            {
                ResetAppleVisual(apple);
            }
        }

        selectedApples.Clear();
    }

    private void TriggerGameOver()
    {
        isGameOver = true;
        isDragging = false;

        if (selectionBoxRect != null)
            selectionBoxRect.gameObject.SetActive(false);

        foreach (var apple in selectedApples)
        {
            ResetAppleVisual(apple);
        }
        selectedApples.Clear();

        if (finalScoreText != null)
            finalScoreText.text = $"FINAL SCORE : {currentScore}";

        if (gameOverPanel != null)
        {
            gameOverPanel.transform.SetAsLastSibling();
            gameOverPanel.SetActive(true);
        }
    }

    private Camera GetCanvasCamera(PointerEventData eventData)
    {
        if (rootCanvas != null && rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            return null;
        return eventData.pressEventCamera != null ? eventData.pressEventCamera : Camera.main;
    }

    private void UpdateSelectionBox(Vector2 start, Vector2 end)
    {
        Vector2 min = Vector2.Min(start, end);
        Vector2 max = Vector2.Max(start, end);

        selectionBoxRect.anchoredPosition = (min + max) * 0.5f;
        selectionBoxRect.sizeDelta = max - min;
    }

    private void CheckApplesInSelection(Camera cam)
    {
        foreach (var apple in selectedApples)
        {
            ResetAppleVisual(apple);
        }
        selectedApples.Clear();

        Vector3[] boxCorners = new Vector3[4];
        selectionBoxRect.GetWorldCorners(boxCorners);

        Vector2 minScreen = RectTransformUtility.WorldToScreenPoint(cam, boxCorners[0]);
        Vector2 maxScreen = RectTransformUtility.WorldToScreenPoint(cam, boxCorners[2]);
        Rect selectionScreenRect = Rect.MinMaxRect(minScreen.x, minScreen.y, maxScreen.x, maxScreen.y);

        foreach (var apple in apples)
        {
            if (apple.isCleared) continue;

            Vector2 appleScreenPos = RectTransformUtility.WorldToScreenPoint(cam, apple.rectTransform.position);

            if (selectionScreenRect.Contains(appleScreenPos))
            {
                selectedApples.Add(apple);
                HighlightApple(apple);
            }
        }
    }

    private void HighlightApple(AppleItem apple)
    {
        if (apple.image != null)
            apple.image.color = Color.Lerp(apple.originalColor, Color.yellow, 0.45f);
    }

    private void ResetAppleVisual(AppleItem apple)
    {
        if (apple.image != null && !apple.isCleared)
            apple.image.color = apple.originalColor;
    }

    /// <summary>
    /// 원본 사과를 즉시 숨기고, 연출 전용 복제본을 생성해 통통 튀어 오르며 떨어지는 애니메이션을 재생합니다.
    /// </summary>
    private void ClearAppleWithAnimation(AppleItem apple, int orderIndex)
    {
        apple.isCleared = true;

        // 원본 그래픽 비활성화 (GridLayoutGroup 빈 자리 유지)
        if (apple.image != null) apple.image.enabled = false;
        if (apple.numberText != null) apple.numberText.enabled = false;

        if (fxContainer == null || apple.gameObject == null) return;

        // 연출 전용 복제본 생성 (GridLayoutGroup의 제약을 받지 않도록 fxContainer에 배치)
        GameObject clone = Instantiate(apple.gameObject, fxContainer);
        clone.name = "ApplePopFX";
        activeFxClones.Add(clone);

        RectTransform cloneRect = clone.GetComponent<RectTransform>();
        cloneRect.position = apple.rectTransform.position;
        cloneRect.sizeDelta = apple.rectTransform.sizeDelta;
        cloneRect.localScale = Vector3.one;

        Image cloneImg = clone.GetComponent<Image>();
        if (cloneImg != null)
        {
            cloneImg.enabled = true;
            cloneImg.color = apple.originalColor;
            cloneImg.raycastTarget = false;
        }

        TextMeshProUGUI cloneTmp = clone.GetComponentInChildren<TextMeshProUGUI>();
        if (cloneTmp != null)
        {
            cloneTmp.enabled = true;
            cloneTmp.raycastTarget = false;
        }

        StartCoroutine(AnimatePopAndFall(clone, cloneRect, cloneImg, cloneTmp, orderIndex));
    }

    private IEnumerator AnimatePopAndFall(GameObject clone, RectTransform rect, Image img, TextMeshProUGUI tmp, int orderIndex)
    {
        // 여러 개가 동시에 터질 때 미세한 시차(0.025초)를 주어 역동감 극대화
        if (orderIndex > 0)
        {
            yield return new WaitForSeconds(orderIndex * 0.025f);
        }

        float elapsed = 0f;
        Vector2 currentPos = rect.anchoredPosition;

        // 초기 속도: 위로 솟구치면서 좌우로 무작위 분산
        Vector2 velocity = new Vector2(
            Random.Range(-popHorizontalSpread, popHorizontalSpread),
            popJumpVelocity + Random.Range(-40f, 60f)
        );

        // 회전 속도 (초당 각도)
        float angularVelocity = Random.Range(-360f, 360f);

        Color startImgColor = img != null ? img.color : Color.white;
        Color startTmpColor = tmp != null ? tmp.color : Color.white;

        while (elapsed < popAnimDuration)
        {
            if (clone == null) yield break;

            float dt = Time.deltaTime;
            elapsed += dt;
            float t = elapsed / popAnimDuration;

            // 1. 중력 적용 포물선 이동
            velocity.y -= popGravity * dt;
            currentPos += velocity * dt;
            rect.anchoredPosition = currentPos;

            // 2. 회전 연출
            rect.Rotate(0f, 0f, angularVelocity * dt);

            // 3. 초반 0.12초간 1.25배로 통통 튕기는 스케일 펀치 효과 후 원래 크기로 복귀
            float scale = 1f;
            if (t < 0.15f)
            {
                scale = Mathf.Lerp(1f, 1.25f, t / 0.15f);
            }
            else if (t < 0.35f)
            {
                scale = Mathf.Lerp(1.25f, 1f, (t - 0.15f) / 0.2f);
            }
            rect.localScale = new Vector3(scale, scale, 1f);

            // 4. 후반부(60% 이후) 서서히 투명해지며 페이드 아웃
            if (t > 0.6f)
            {
                float alpha = Mathf.Lerp(1f, 0f, (t - 0.6f) / 0.4f);
                if (img != null) img.color = new Color(startImgColor.r, startImgColor.g, startImgColor.b, alpha);
                if (tmp != null) tmp.color = new Color(startTmpColor.r, startTmpColor.g, startTmpColor.b, alpha);
            }

            yield return null;
        }

        if (clone != null)
        {
            activeFxClones.Remove(clone);
            Destroy(clone);
        }
    }

    private void CleanupAllFxClones()
    {
        for (int i = activeFxClones.Count - 1; i >= 0; i--)
        {
            if (activeFxClones[i] != null)
            {
                Destroy(activeFxClones[i]);
            }
        }
        activeFxClones.Clear();
    }

    private void CreateFxContainer()
    {
        if (rootCanvas == null) return;

        Transform existing = rootCanvas.transform.Find("AppleFxContainer");
        if (existing != null)
        {
            fxContainer = existing;
            return;
        }

        GameObject fxObj = new GameObject("AppleFxContainer");
        fxObj.transform.SetParent(rootCanvas.transform, false);
        RectTransform rt = fxObj.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        fxContainer = rt;
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"SCORE : {currentScore}";
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int sec = Mathf.CeilToInt(remainingTime);
            timerText.text = $"TIME : {sec}s";
            timerText.color = remainingTime <= 10f ? new Color(0.9f, 0.2f, 0.2f) : new Color(0.2f, 0.66f, 0.33f);
        }

        if (timerSlider != null)
        {
            timerSlider.value = Mathf.Clamp01(remainingTime / gameDuration);
        }
    }

    private void EnsureUISetup()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<StandaloneInputModule>();
        }

        if (rootCanvas != null && rootCanvas.GetComponent<GraphicRaycaster>() == null)
        {
            rootCanvas.gameObject.AddComponent<GraphicRaycaster>();
        }

        if (fxContainer != null)
        {
            fxContainer.SetAsLastSibling();
        }

        if (dragAreaRect != null)
        {
            Image dragImg = dragAreaRect.GetComponent<Image>();
            if (dragImg == null)
            {
                dragImg = dragAreaRect.gameObject.AddComponent<Image>();
                dragImg.color = new Color(0f, 0f, 0f, 0f);
            }
            dragImg.raycastTarget = true;
            dragAreaRect.SetAsLastSibling();
        }

        if (resetButton != null)
        {
            resetButton.transform.SetAsLastSibling();
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.transform.SetAsLastSibling();
        }

        if (selectionBoxRect != null)
        {
            Image selImg = selectionBoxRect.GetComponent<Image>();
            if (selImg != null) selImg.raycastTarget = false;
        }
    }

    private void CreateTimerAndResetUIIfMissing()
    {
        if (rootCanvas == null) return;
        Transform canvasTransform = rootCanvas.transform;

        if (timerText == null)
        {
            GameObject timerObj = new GameObject("TimerText");
            timerObj.transform.SetParent(canvasTransform, false);
            RectTransform rt = timerObj.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = new Vector2(190f, -45f);
            rt.sizeDelta = new Vector2(300f, 60f);

            timerText = timerObj.AddComponent<TextMeshProUGUI>();
            timerText.fontSize = 38f;
            timerText.fontStyle = FontStyles.Bold;
            timerText.alignment = TextAlignmentOptions.Left;
            timerText.raycastTarget = false;
        }

        if (timerSlider == null)
        {
            GameObject sliderObj = new GameObject("TimerSlider");
            sliderObj.transform.SetParent(canvasTransform, false);
            RectTransform sliderRt = sliderObj.AddComponent<RectTransform>();
            sliderRt.anchorMin = new Vector2(1f, 0.5f);
            sliderRt.anchorMax = new Vector2(1f, 0.5f);
            sliderRt.pivot = new Vector2(0.5f, 0.5f);
            sliderRt.anchoredPosition = new Vector2(-110f, -30f);
            sliderRt.sizeDelta = new Vector2(28f, 900f);

            Image bgImg = sliderObj.AddComponent<Image>();
            bgImg.color = new Color(0.82f, 0.92f, 0.78f, 1f);
            bgImg.raycastTarget = false;

            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderObj.transform, false);
            RectTransform fillAreaRt = fillArea.AddComponent<RectTransform>();
            fillAreaRt.anchorMin = Vector2.zero;
            fillAreaRt.anchorMax = Vector2.one;
            fillAreaRt.offsetMin = new Vector2(4f, 4f);
            fillAreaRt.offsetMax = new Vector2(-4f, -4f);

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            RectTransform fillRt = fill.AddComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;

            Image fillImg = fill.AddComponent<Image>();
            ColorUtility.TryParseHtmlString("#34A853", out Color greenBar);
            fillImg.color = greenBar;
            fillImg.raycastTarget = false;

            timerSlider = sliderObj.AddComponent<Slider>();
            timerSlider.interactable = false;
            timerSlider.transition = Selectable.Transition.None;
            timerSlider.direction = Slider.Direction.BottomToTop;
            timerSlider.fillRect = fillRt;
            timerSlider.minValue = 0f;
            timerSlider.maxValue = 1f;
            timerSlider.value = 1f;
        }

        if (resetButton == null)
        {
            GameObject btnObj = new GameObject("ResetButton");
            btnObj.transform.SetParent(canvasTransform, false);
            RectTransform btnRt = btnObj.AddComponent<RectTransform>();
            btnRt.anchorMin = new Vector2(1f, 1f);
            btnRt.anchorMax = new Vector2(1f, 1f);
            btnRt.pivot = new Vector2(1f, 0.5f);
            btnRt.anchoredPosition = new Vector2(-190f, -45f);
            btnRt.sizeDelta = new Vector2(160f, 54f);

            Image btnImg = btnObj.AddComponent<Image>();
            ColorUtility.TryParseHtmlString("#34A853", out Color btnColor);
            btnImg.color = btnColor;
            btnImg.raycastTarget = true;

            resetButton = btnObj.AddComponent<Button>();
            resetButton.targetGraphic = btnImg;

            GameObject btnTextObj = new GameObject("Text");
            btnTextObj.transform.SetParent(btnObj.transform, false);
            RectTransform txtRt = btnTextObj.AddComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = Vector2.zero;
            txtRt.offsetMax = Vector2.zero;

            TextMeshProUGUI btnTmp = btnTextObj.AddComponent<TextMeshProUGUI>();
            btnTmp.text = "RESET";
            btnTmp.fontSize = 28f;
            btnTmp.fontStyle = FontStyles.Bold;
            btnTmp.alignment = TextAlignmentOptions.Center;
            btnTmp.color = Color.white;
            btnTmp.raycastTarget = false;
        }

        if (gameOverPanel == null)
        {
            gameOverPanel = new GameObject("GameOverPanel");
            gameOverPanel.transform.SetParent(canvasTransform, false);
            RectTransform panelRt = gameOverPanel.AddComponent<RectTransform>();
            panelRt.anchorMin = Vector2.zero;
            panelRt.anchorMax = Vector2.one;
            panelRt.offsetMin = Vector2.zero;
            panelRt.offsetMax = Vector2.zero;

            Image dimImg = gameOverPanel.AddComponent<Image>();
            dimImg.color = new Color(0f, 0f, 0f, 0.65f);
            dimImg.raycastTarget = true;

            GameObject cardObj = new GameObject("PopupCard");
            cardObj.transform.SetParent(gameOverPanel.transform, false);
            RectTransform cardRt = cardObj.AddComponent<RectTransform>();
            cardRt.anchorMin = new Vector2(0.5f, 0.5f);
            cardRt.anchorMax = new Vector2(0.5f, 0.5f);
            cardRt.sizeDelta = new Vector2(600f, 380f);

            Image cardImg = cardObj.AddComponent<Image>();
            cardImg.color = new Color(0.95f, 0.99f, 0.93f, 1f);

            GameObject titleObj = new GameObject("TitleText");
            titleObj.transform.SetParent(cardObj.transform, false);
            RectTransform titleRt = titleObj.AddComponent<RectTransform>();
            titleRt.anchoredPosition = new Vector2(0f, 100f);
            titleRt.sizeDelta = new Vector2(500f, 80f);

            TextMeshProUGUI titleTmp = titleObj.AddComponent<TextMeshProUGUI>();
            titleTmp.text = "TIME UP!";
            titleTmp.fontSize = 54f;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.alignment = TextAlignmentOptions.Center;
            titleTmp.color = new Color(0.9f, 0.22f, 0.21f);

            GameObject finalObj = new GameObject("FinalScoreText");
            finalObj.transform.SetParent(cardObj.transform, false);
            RectTransform finalRt = finalObj.AddComponent<RectTransform>();
            finalRt.anchoredPosition = new Vector2(0f, 10f);
            finalRt.sizeDelta = new Vector2(500f, 70f);

            finalScoreText = finalObj.AddComponent<TextMeshProUGUI>();
            finalScoreText.text = "FINAL SCORE : 0";
            finalScoreText.fontSize = 40f;
            finalScoreText.fontStyle = FontStyles.Bold;
            finalScoreText.alignment = TextAlignmentOptions.Center;
            finalScoreText.color = new Color(0.2f, 0.66f, 0.33f);

            GameObject retryObj = new GameObject("RetryButton");
            retryObj.transform.SetParent(cardObj.transform, false);
            RectTransform retryRt = retryObj.AddComponent<RectTransform>();
            retryRt.anchoredPosition = new Vector2(0f, -100f);
            retryRt.sizeDelta = new Vector2(260f, 70f);

            Image retryImg = retryObj.AddComponent<Image>();
            retryImg.color = new Color(0.2f, 0.66f, 0.33f);

            Button retryBtn = retryObj.AddComponent<Button>();
            retryBtn.targetGraphic = retryImg;
            retryBtn.onClick.AddListener(ResetGame);

            GameObject retryTxtObj = new GameObject("Text");
            retryTxtObj.transform.SetParent(retryObj.transform, false);
            RectTransform retryTxtRt = retryTxtObj.AddComponent<RectTransform>();
            retryTxtRt.anchorMin = Vector2.zero;
            retryTxtRt.anchorMax = Vector2.one;
            retryTxtRt.offsetMin = Vector2.zero;
            retryTxtRt.offsetMax = Vector2.zero;

            TextMeshProUGUI retryTmp = retryTxtObj.AddComponent<TextMeshProUGUI>();
            retryTmp.text = "PLAY AGAIN";
            retryTmp.fontSize = 32f;
            retryTmp.fontStyle = FontStyles.Bold;
            retryTmp.alignment = TextAlignmentOptions.Center;
            retryTmp.color = Color.white;

            gameOverPanel.SetActive(false);
        }
    }
}
