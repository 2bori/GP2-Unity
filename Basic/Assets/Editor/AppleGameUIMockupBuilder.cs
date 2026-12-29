using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class AppleGameUIMockupBuilder : EditorWindow
{
    [MenuItem("Tools/Apple Game/Build UI Mockup")]
    public static void BuildUIMockup()
    {
        // 1. TMP Essentials 확인 안내
        if (!Directory.Exists("Assets/TextMesh Pro"))
        {
            Debug.LogWarning("[AppleGame] TextMeshPro 리소스가 아직 임포트되지 않았을 수 있습니다. 텍스트가 보이지 않으면 'Window > TextMeshPro > Import TMP Essential Resources'를 실행하세요.");
        }

        // 2. 기존 동일 이름 Canvas 제거 (중복 생성 방지)
        GameObject existingCanvas = GameObject.Find("AppleGameCanvas");
        if (existingCanvas != null)
        {
            DestroyImmediate(existingCanvas);
        }

        // 3. Canvas 생성 및 설정
        GameObject canvasObj = new GameObject("AppleGameCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // 4. EventSystem 생성 (없을 경우)
        if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        // 5. Background 생성
        GameObject bgObj = CreateUIObject("Background", canvasObj.transform);
        SetStretch(bgObj.GetComponent<RectTransform>(), 0, 0, 0, 0);
        Image bgImage = bgObj.AddComponent<Image>();
        ColorUtility.TryParseHtmlString("#EBFCE3", out Color bgColor);
        bgImage.color = bgColor;
        bgImage.raycastTarget = false;

        // 6. ScoreText 생성
        GameObject scoreObj = CreateUIObject("ScoreText", canvasObj.transform);
        RectTransform scoreRect = scoreObj.GetComponent<RectTransform>();
        scoreRect.anchorMin = new Vector2(0.5f, 1f);
        scoreRect.anchorMax = new Vector2(0.5f, 1f);
        scoreRect.pivot = new Vector2(0.5f, 0.5f);
        scoreRect.anchoredPosition = new Vector2(0f, -45f);
        scoreRect.sizeDelta = new Vector2(400f, 70f);

        TextMeshProUGUI scoreTmp = scoreObj.AddComponent<TextMeshProUGUI>();
        scoreTmp.text = "SCORE : 0";
        scoreTmp.fontSize = 48f;
        scoreTmp.fontStyle = FontStyles.Bold;
        scoreTmp.alignment = TextAlignmentOptions.Center;
        ColorUtility.TryParseHtmlString("#34A853", out Color scoreColor);
        scoreTmp.color = scoreColor;
        scoreTmp.raycastTarget = false;

        // 7. BoardPanel 생성 (17 x 10 Grid)
        GameObject boardObj = CreateUIObject("BoardPanel", canvasObj.transform);
        RectTransform boardRect = boardObj.GetComponent<RectTransform>();
        boardRect.anchorMin = new Vector2(0.5f, 0.5f);
        boardRect.anchorMax = new Vector2(0.5f, 0.5f);
        boardRect.pivot = new Vector2(0.5f, 0.5f);
        boardRect.anchoredPosition = new Vector2(0f, -30f);
        boardRect.sizeDelta = new Vector2(1540f, 940f);

        GridLayoutGroup grid = boardObj.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(80f, 85f);
        grid.spacing = new Vector2(10f, 10f);
        grid.childAlignment = TextAnchor.MiddleCenter;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 17;

        // 8. ApplePrefab 생성 및 저장
        GameObject applePrefab = CreateApplePrefabAsset();

        // 9. 목업 확인용 170개 사과 배치 (17 x 10)
        for (int i = 0; i < 170; i++)
        {
            GameObject appleInstance = (GameObject)PrefabUtility.InstantiatePrefab(applePrefab, boardObj.transform);
            appleInstance.name = $"Apple_{i / 17}_{i % 17}";
            TextMeshProUGUI numText = appleInstance.GetComponentInChildren<TextMeshProUGUI>();
            if (numText != null)
            {
                numText.text = Random.Range(1, 10).ToString();
            }
        }

        // 10. DragArea & SelectionBox 생성
        GameObject dragAreaObj = CreateUIObject("DragArea", canvasObj.transform);
        SetStretch(dragAreaObj.GetComponent<RectTransform>(), 0, 0, 0, 0);
        Image dragAreaImg = dragAreaObj.AddComponent<Image>();
        dragAreaImg.color = new Color(0f, 0f, 0f, 0f); // 완전 투명
        dragAreaImg.raycastTarget = true;

        GameObject selBoxObj = CreateUIObject("SelectionBox", dragAreaObj.transform);
        RectTransform selRect = selBoxObj.GetComponent<RectTransform>();
        selRect.anchorMin = new Vector2(0.5f, 0.5f);
        selRect.anchorMax = new Vector2(0.5f, 0.5f);
        selRect.pivot = new Vector2(0.5f, 0.5f);
        selRect.sizeDelta = new Vector2(200f, 200f);

        Image selImg = selBoxObj.AddComponent<Image>();
        selImg.color = new Color(1f, 0.92f, 0.23f, 70f / 255f); // 반투명 노란색
        selImg.raycastTarget = false;

        Outline selOutline = selBoxObj.AddComponent<Outline>();
        ColorUtility.TryParseHtmlString("#FBC02D", out Color outlineColor);
        selOutline.effectColor = outlineColor;
        selOutline.effectDistance = new Vector2(2f, -2f);

        selBoxObj.SetActive(false); // 초기 비활성화

        Selection.activeGameObject = canvasObj;
        Debug.Log("[AppleGame] UI 목업(17x10) 및 ApplePrefab 생성이 완료되었습니다!");
    }

    private static GameObject CreateApplePrefabAsset()
    {
        if (!Directory.Exists("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        // 임시 Apple 오브젝트 구성
        GameObject appleRoot = CreateUIObject("ApplePrefab", null);
        RectTransform rootRect = appleRoot.GetComponent<RectTransform>();
        rootRect.sizeDelta = new Vector2(80f, 85f);

        Image appleImg = appleRoot.AddComponent<Image>();
        // 기본 원형 스프라이트 적용 (추후 사과 스프라이트로 교체 가능)
        appleImg.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        ColorUtility.TryParseHtmlString("#E53935", out Color appleRed);
        appleImg.color = appleRed;
        appleImg.raycastTarget = false;

        // 자식 NumberText 구성
        GameObject numObj = CreateUIObject("NumberText", appleRoot.transform);
        SetStretch(numObj.GetComponent<RectTransform>(), 0f, 12f, 0f, 0f);

        TextMeshProUGUI numTmp = numObj.AddComponent<TextMeshProUGUI>();
        numTmp.text = "5";
        numTmp.fontSize = 38f;
        numTmp.fontStyle = FontStyles.Bold;
        numTmp.alignment = TextAlignmentOptions.Center;
        numTmp.color = Color.white;
        numTmp.raycastTarget = false;

        string prefabPath = "Assets/Prefabs/ApplePrefab.prefab";
        GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(appleRoot, prefabPath);
        DestroyImmediate(appleRoot);

        return savedPrefab;
    }

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject obj = new GameObject(name);
        obj.AddComponent<RectTransform>();
        if (parent != null)
        {
            obj.transform.SetParent(parent, false);
        }
        return obj;
    }

    private static void SetStretch(RectTransform rect, float left, float top, float right, float bottom)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }
}
