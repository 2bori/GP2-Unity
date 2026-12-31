#if UNITY_EDITOR
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using TMPro;
using WeaponClicker;

public class WeaponClickerEditorBuilder : EditorWindow
{
    [MenuItem("Tools/Weapon Clicker/1. Build All Scenes & Setup")]
    public static void BuildAllScenes()
    {
        string sceneDir = "Assets/Scenes";
        if (!Directory.Exists(sceneDir))
            Directory.CreateDirectory(sceneDir);

        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>();

        buildScenes.Add(CreateScene(sceneDir, "01_Title", (canvas) =>
        {
            CreateTMPText(canvas.transform, "TitleText", "전설의 대장장이 (Weapon Clicker)", 48, new Vector2(0, 120));
            CreateTMPButton(canvas.transform, "Btn_Start", "게임 시작", new Vector2(0, -40), new Vector2(260, 70));
        }));

        buildScenes.Add(CreateScene(sceneDir, "02_Game", (canvas) =>
        {
            CreateTMPText(canvas.transform, "GuideText", "[화면 빈 곳을 좌클릭하여 무기 강화]", 26, new Vector2(0, 290));

            // 중앙 무기 비주얼 조형물 생성 (검신 + 코등이 + 손잡이 + 오라 + 등급 배지)
            CreateWeaponVisual(canvas.transform, new Vector2(0, 115));

            CreateTMPText(canvas.transform, "StatusText", "상태 로딩 중...", 28, new Vector2(0, -55));
            CreateTMPText(canvas.transform, "LogText", "좌클릭으로 무기를 강화하세요!", 24, new Vector2(0, -165));

            CreateTMPButton(canvas.transform, "Btn_Sell", "무기 판매하기", new Vector2(-160, -255), new Vector2(240, 60));
            CreateTMPButton(canvas.transform, "Btn_ToShop", "강화 상점 이동", new Vector2(160, -255), new Vector2(240, 60));
        }));

        buildScenes.Add(CreateScene(sceneDir, "03_Shop", (canvas) =>
        {
            CreateTMPText(canvas.transform, "ShopTitle", "대장간 강화 도구 상점", 42, new Vector2(0, 220));
            CreateTMPText(canvas.transform, "StatusText", "상점 정보 로딩 중...", 30, new Vector2(0, 80));
            CreateTMPText(canvas.transform, "LogText", "원하는 도구를 구매하세요.", 26, new Vector2(0, -40));

            CreateTMPButton(canvas.transform, "Btn_BuyCharm", "행운의 부적 (+5%)", new Vector2(-180, -150), new Vector2(280, 65));
            CreateTMPButton(canvas.transform, "Btn_BuyShield", "파괴 방지권 (+1개)", new Vector2(180, -150), new Vector2(280, 65));
            CreateTMPButton(canvas.transform, "Btn_BackToGame", "대장간으로 돌아가기", new Vector2(0, -250), new Vector2(300, 60));
        }));

        buildScenes.Add(CreateScene(sceneDir, "04_Result", (canvas) =>
        {
            CreateTMPText(canvas.transform, "ResultTitle", "게임 클리어!", 50, new Vector2(0, 150));
            CreateTMPText(canvas.transform, "StatusText", "최종 결과", 34, new Vector2(0, 20));
            CreateTMPButton(canvas.transform, "Btn_Restart", "타이틀로 돌아가기", new Vector2(0, -140), new Vector2(280, 70));
        }));

        EditorBuildSettings.scenes = buildScenes.ToArray();
        EditorSceneManager.OpenScene($"{sceneDir}/01_Title.unity");
        Debug.Log("[WeaponClicker] 무기 강화 모션 및 4개 씬 구성이 완료되었습니다!");
    }

    [MenuItem("Tools/Weapon Clicker/2. Export UnityPackage (Download)")]
    public static void ExportPackage()
    {
        string exportPath = EditorUtility.SaveFilePanel("Export Weapon Clicker Package", "", "WeaponClickerWithMotion.unitypackage", "unitypackage");
        if (string.IsNullOrEmpty(exportPath)) return;

        string[] assets = new string[]
        {
            "Assets/Scripts",
            "Assets/Editor",
            "Assets/Scenes"
        };

        AssetDatabase.ExportPackage(assets, exportPath, ExportPackageOptions.Recurse);
        EditorUtility.RevealInFinder(exportPath);
        Debug.Log($"[WeaponClicker] 패키지 내보내기 완료: {exportPath}");
    }

    private static void CreateWeaponVisual(Transform parent, Vector2 anchoredPos)
    {
        GameObject root = new GameObject("WeaponVisualRoot");
        root.transform.SetParent(parent, false);
        RectTransform rootRect = root.AddComponent<RectTransform>();
        rootRect.anchoredPosition = anchoredPos;
        rootRect.sizeDelta = new Vector2(220, 220);

        // 배경 오라 (Glow)
        GameObject glow = new GameObject("WeaponGlow");
        glow.transform.SetParent(root.transform, false);
        Image glowImg = glow.AddComponent<Image>();
        glowImg.color = new Color(0.75f, 0.75f, 0.78f, 0.12f);
        glowImg.raycastTarget = false;
        RectTransform glowRect = glow.GetComponent<RectTransform>();
        glowRect.sizeDelta = new Vector2(180, 180);
        glowRect.localRotation = Quaternion.Euler(0, 0, 45f);

        // 검신 (Blade)
        GameObject blade = new GameObject("WeaponBlade");
        blade.transform.SetParent(root.transform, false);
        Image bladeImg = blade.AddComponent<Image>();
        bladeImg.color = new Color(0.75f, 0.75f, 0.78f, 1f);
        bladeImg.raycastTarget = false;
        RectTransform bladeRect = blade.GetComponent<RectTransform>();
        bladeRect.anchoredPosition = new Vector2(15, 20);
        bladeRect.sizeDelta = new Vector2(28, 130);
        bladeRect.localRotation = Quaternion.Euler(0, 0, -35f);

        // 코등이 (Guard)
        GameObject guard = new GameObject("WeaponGuard");
        guard.transform.SetParent(root.transform, false);
        Image guardImg = guard.AddComponent<Image>();
        guardImg.color = new Color(0.85f, 0.65f, 0.2f, 1f);
        guardImg.raycastTarget = false;
        RectTransform guardRect = guard.GetComponent<RectTransform>();
        guardRect.anchoredPosition = new Vector2(-22, -32);
        guardRect.sizeDelta = new Vector2(68, 14);
        guardRect.localRotation = Quaternion.Euler(0, 0, -35f);

        // 손잡이 (Hilt)
        GameObject hilt = new GameObject("WeaponHilt");
        hilt.transform.SetParent(root.transform, false);
        Image hiltImg = hilt.AddComponent<Image>();
        hiltImg.color = new Color(0.35f, 0.22f, 0.12f, 1f);
        hiltImg.raycastTarget = false;
        RectTransform hiltRect = hilt.GetComponent<RectTransform>();
        hiltRect.anchoredPosition = new Vector2(-42, -60);
        hiltRect.sizeDelta = new Vector2(14, 42);
        hiltRect.localRotation = Quaternion.Euler(0, 0, -35f);

        // 등급 표시 배지 (+0, +1 ...)
        TMP_Text badge = CreateTMPText(root.transform, "WeaponLevelBadge", "+0", 30, new Vector2(75, -65));
        badge.color = new Color(1f, 0.92f, 0.4f, 1f);
        badge.raycastTarget = false;
        badge.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 50);
    }

    private static EditorBuildSettingsScene CreateScene(string dir, string sceneName, System.Action<Canvas> buildUI)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        if (sceneName == "01_Title")
        {
            GameObject bootstrapObj = new GameObject("[GameBootstrap]");
            bootstrapObj.AddComponent<GameBootstrap>();
        }

        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<EventSystem>();
        eventSystemObj.AddComponent<InputSystemUIInputModule>();

        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        canvasObj.AddComponent<GraphicRaycaster>();

        buildUI?.Invoke(canvas);

        string path = $"{dir}/{sceneName}.unity";
        EditorSceneManager.SaveScene(scene, path);
        return new EditorBuildSettingsScene(path, true);
    }

    private static TMP_Text CreateTMPText(Transform parent, string name, string content, float fontSize, Vector2 anchoredPos)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = new Vector2(900, 140);
        return tmp;
    }

    private static Button CreateTMPButton(Transform parent, string name, string label, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = new Color(0.2f, 0.45f, 0.75f, 1f);

        Button btn = go.AddComponent<Button>();
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;

        TMP_Text tmp = CreateTMPText(go.transform, "Text", label, 26, Vector2.zero);
        tmp.GetComponent<RectTransform>().sizeDelta = size;

        return btn;
    }
}
#endif
