#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using TMPro;

namespace ClickShooterGame.EditorTools
{
    public static class ClickShooterMultiSceneBuilder
    {
        private const string SceneFolder = "Assets/Scenes";

        [MenuItem("Tools/ClickShooter/Build All 4 Scenes & Add To BuildSettings")]
        public static void BuildAllFourScenes()
        {
            if (!Directory.Exists(SceneFolder))
            {
                Directory.CreateDirectory(SceneFolder);
                AssetDatabase.Refresh();
            }

            string titlePath = $"{SceneFolder}/{SceneNames.Title}.unity";
            string gamePath = $"{SceneFolder}/{SceneNames.Game}.unity";
            string resultPath = $"{SceneFolder}/{SceneNames.Result}.unity";
            string shopPath = $"{SceneFolder}/{SceneNames.Shop}.unity";

            BuildTitleScene(titlePath);
            BuildGameScene(gamePath);
            BuildResultScene(resultPath);
            BuildShopScene(shopPath);

            // Build Settings에 4개 씬 순서대로 자동 등록 (TitleScene이 0번 시작 씬)
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(titlePath, true),
                new EditorBuildSettingsScene(gamePath, true),
                new EditorBuildSettingsScene(resultPath, true),
                new EditorBuildSettingsScene(shopPath, true)
            };

            // 작업 완료 후 TitleScene 열기
            EditorSceneManager.OpenScene(titlePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[ClickShooter] TitleScene, GameScene, ResultScene, ShopScene 4개 씬 생성 및 Build Settings 등록이 완료되었습니다!");
        }

        private static void BuildTitleScene(string savePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupCameraAndEventSystem(new Color(0.09f, 0.11f, 0.16f));

            // 전역 GameManager 배치 (DontDestroyOnLoad)
            GameObject gmGo = new GameObject("GameManager");
            GameManager gm = gmGo.AddComponent<GameManager>();
            gm.roundDuration = 30f;
            gm.gold = 100;
            gm.damageUpgradeCost = 50;
            gm.magazineUpgradeCost = 50;
            gm.damageBonusPerLevel = 5;
            gm.magazineBonusPerLevel = 3;
            gm.InitializeDefaultWeapons();

            Canvas canvas = CreateMainCanvas();
            GameObject rootPanel = CreatePanel(canvas.transform, "TitleRootPanel", new Color(0.08f, 0.1f, 0.14f, 0.95f));

            CreateTMPText(rootPanel.transform, "TitleLogoText", "CLICK SHOOTER", 76, new Vector2(0, 210), new Vector2(850, 120));
            TMP_Text goldSummary = CreateTMPText(rootPanel.transform, "CurrentGoldSummaryText", "보유 자원: 100 G", 30, new Vector2(0, 120), new Vector2(500, 50));
            Button startBtn = CreateTMPButton(rootPanel.transform, "StartButton", "START GAME", new Vector2(0, 20), new Vector2(360, 85), new Color(0.2f, 0.65f, 0.35f));
            Button settingsBtn = CreateTMPButton(rootPanel.transform, "SettingsButton", "SETTINGS", new Vector2(0, -85), new Vector2(360, 75), new Color(0.3f, 0.35f, 0.45f));

            // 설정 팝업
            GameObject settingsPanel = CreatePanel(canvas.transform, "SettingsPopupPanel", new Color(0.15f, 0.18f, 0.24f, 0.98f));
            RectTransform settingsRect = settingsPanel.GetComponent<RectTransform>();
            settingsRect.anchorMin = new Vector2(0.5f, 0.5f);
            settingsRect.anchorMax = new Vector2(0.5f, 0.5f);
            settingsRect.sizeDelta = new Vector2(660, 480);

            CreateTMPText(settingsPanel.transform, "SettingsHeader", "설정 (SETTINGS)", 42, new Vector2(0, 170), new Vector2(500, 60));
            TMP_Text volText = CreateTMPText(settingsPanel.transform, "VolumeValueText", "볼륨: 80%", 28, new Vector2(0, 85), new Vector2(450, 40));
            Slider volSlider = CreateSlider(settingsPanel.transform, "VolumeSlider", new Vector2(0, 40), new Vector2(420, 30), 0f, 1f, 0.8f);

            TMP_Text durText = CreateTMPText(settingsPanel.transform, "DurationValueText", "라운드 시간: 30초", 28, new Vector2(0, -30), new Vector2(450, 40));
            Slider durSlider = CreateSlider(settingsPanel.transform, "DurationSlider", new Vector2(0, -75), new Vector2(420, 30), 10f, 90f, 30f);

            Button closeSettingsBtn = CreateTMPButton(settingsPanel.transform, "CloseSettingsButton", "닫기 (CLOSE)", new Vector2(0, -165), new Vector2(260, 65), new Color(0.75f, 0.25f, 0.25f));
            settingsPanel.SetActive(false);

            // TitleSceneController 연결
            GameObject ctrlGo = new GameObject("TitleSceneController");
            TitleSceneController ctrl = ctrlGo.AddComponent<TitleSceneController>();
            ctrl.startButton = startBtn;
            ctrl.openSettingsButton = settingsBtn;
            ctrl.currentGoldSummaryText = goldSummary;
            ctrl.settingsPopupPanel = settingsPanel;
            ctrl.closeSettingsButton = closeSettingsBtn;
            ctrl.volumeSlider = volSlider;
            ctrl.volumeValueText = volText;
            ctrl.durationSlider = durSlider;
            ctrl.durationValueText = durText;

            EditorSceneManager.SaveScene(scene, savePath);
        }

        private static void BuildGameScene(string savePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupCameraAndEventSystem(new Color(0.13f, 0.16f, 0.21f));

            // 1. GameRoundController
            GameObject roundGo = new GameObject("GameRoundController");
            GameRoundController roundCtrl = roundGo.AddComponent<GameRoundController>();

            // 2. WeaponController
            GameObject weaponGo = new GameObject("WeaponController");
            WeaponController weaponCtrl = weaponGo.AddComponent<WeaponController>();
            weaponCtrl.reloadDuration = 1.2f;
            weaponCtrl.roundController = roundCtrl;

            // 3. EnemySpawner
            GameObject spawnerGo = new GameObject("EnemySpawner");
            EnemySpawner spawner = spawnerGo.AddComponent<EnemySpawner>();
            spawner.spawnInterval = 1.2f;
            spawner.maxAliveEnemies = 8;
            spawner.baseEnemyHp = 50;
            spawner.baseEnemyReward = 25;
            spawner.baseEnemySpeed = 2.0f;
            spawner.roundController = roundCtrl;

            // 4. HUD Canvas & GameHUDController
            Canvas canvas = CreateMainCanvas();
            GameObject hudPanel = CreatePanel(canvas.transform, "HUDPanel", new Color(0, 0, 0, 0));
            hudPanel.GetComponent<Image>().raycastTarget = false;

            TMP_Text timerTxt = CreateTMPText(hudPanel.transform, "TimerText", "남은 시간: 30.0s", 34, new Vector2(0, 480), new Vector2(450, 60));
            TMP_Text wpnTxt = CreateTMPText(hudPanel.transform, "WeaponNameText", "무기: 권총 (Pistol)", 30, new Vector2(-680, 480), new Vector2(480, 60));
            TMP_Text goldTxt = CreateTMPText(hudPanel.transform, "SessionGoldText", "획득 골드: 0 G", 30, new Vector2(680, 480), new Vector2(450, 60));
            TMP_Text ammoTxt = CreateTMPText(hudPanel.transform, "AmmoText", "탄약: 12 / 12", 36, new Vector2(680, -470), new Vector2(450, 60));
            CreateTMPText(hudPanel.transform, "ControlHintText", "[좌클릭: 사격 / R 또는 우클릭: 재장전]", 22, new Vector2(0, -480), new Vector2(650, 40));

            GameObject hudCtrlGo = new GameObject("GameHUDController");
            GameHUDController hudCtrl = hudCtrlGo.AddComponent<GameHUDController>();
            hudCtrl.timerText = timerTxt;
            hudCtrl.weaponNameText = wpnTxt;
            hudCtrl.sessionGoldText = goldTxt;
            hudCtrl.ammoText = ammoTxt;
            hudCtrl.roundController = roundCtrl;
            hudCtrl.weaponController = weaponCtrl;

            EditorSceneManager.SaveScene(scene, savePath);
        }

        private static void BuildResultScene(string savePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupCameraAndEventSystem(new Color(0.08f, 0.11f, 0.15f));

            Canvas canvas = CreateMainCanvas();
            GameObject resultPanel = CreatePanel(canvas.transform, "ResultPanel", new Color(0.08f, 0.11f, 0.15f, 0.96f));

            CreateTMPText(resultPanel.transform, "ResultHeader", "라운드 결과 (RESULT)", 58, new Vector2(0, 240), new Vector2(700, 80));
            TMP_Text resKills = CreateTMPText(resultPanel.transform, "KillsText", "처치한 적: 0 마리", 36, new Vector2(0, 110), new Vector2(650, 55));
            TMP_Text resEarned = CreateTMPText(resultPanel.transform, "EarnedGoldText", "이번 라운드 획득 자원: +0 G", 40, new Vector2(0, 40), new Vector2(780, 60));
            TMP_Text resTotal = CreateTMPText(resultPanel.transform, "TotalGoldText", "총 보유 자원: 100 G", 34, new Vector2(0, -30), new Vector2(650, 55));

            Button goShopBtn = CreateTMPButton(resultPanel.transform, "GoToShopButton", "상점 이동 (SHOP)", new Vector2(-190, -170), new Vector2(320, 80), new Color(0.2f, 0.55f, 0.85f));
            Button backTitleBtn = CreateTMPButton(resultPanel.transform, "BackToTitleButton", "타이틀로 (TITLE)", new Vector2(190, -170), new Vector2(320, 80), new Color(0.35f, 0.38f, 0.45f));

            GameObject ctrlGo = new GameObject("ResultSceneController");
            ResultSceneController ctrl = ctrlGo.AddComponent<ResultSceneController>();
            ctrl.killsText = resKills;
            ctrl.earnedGoldText = resEarned;
            ctrl.totalGoldText = resTotal;
            ctrl.goToShopButton = goShopBtn;
            ctrl.backToTitleButton = backTitleBtn;

            EditorSceneManager.SaveScene(scene, savePath);
        }

        private static void BuildShopScene(string savePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupCameraAndEventSystem(new Color(0.09f, 0.11f, 0.16f));

            Canvas canvas = CreateMainCanvas();
            GameObject shopPanel = CreatePanel(canvas.transform, "ShopPanel", new Color(0.09f, 0.11f, 0.16f, 0.96f));

            CreateTMPText(shopPanel.transform, "ShopHeader", "무기 및 업그레이드 상점 (SHOP)", 50, new Vector2(0, 390), new Vector2(850, 70));
            TMP_Text shopGoldTxt = CreateTMPText(shopPanel.transform, "ShopGoldText", "보유 자원: 100 G", 36, new Vector2(0, 315), new Vector2(600, 50));
            TMP_Text shopStatsTxt = CreateTMPText(shopPanel.transform, "ShopCurrentStatsText", "장착 무기: 권총 | 공격력: 25 | 장탄수: 12", 28, new Vector2(0, 255), new Vector2(950, 45));

            Button upgDmgBtn = CreateTMPButton(shopPanel.transform, "UpgradeDamageButton", "공격력 강화", new Vector2(-230, 130), new Vector2(400, 100), new Color(0.75f, 0.35f, 0.2f));
            Button upgMagBtn = CreateTMPButton(shopPanel.transform, "UpgradeMagazineButton", "장탄수 강화", new Vector2(230, 130), new Vector2(400, 100), new Color(0.25f, 0.55f, 0.75f));

            Button pistolBtn = CreateTMPButton(shopPanel.transform, "PistolButton", "권총 (Pistol)", new Vector2(-360, -30), new Vector2(310, 110), new Color(0.3f, 0.45f, 0.35f));
            Button shotgunBtn = CreateTMPButton(shopPanel.transform, "ShotgunButton", "샷건 (Shotgun)", new Vector2(0, -30), new Vector2(310, 110), new Color(0.3f, 0.45f, 0.35f));
            Button rifleBtn = CreateTMPButton(shopPanel.transform, "AutoRifleButton", "자동소총 (Auto Rifle)", new Vector2(360, -30), new Vector2(310, 110), new Color(0.3f, 0.45f, 0.35f));

            Button nextRoundBtn = CreateTMPButton(shopPanel.transform, "NextRoundButton", "다음 라운드 시작", new Vector2(-190, -230), new Vector2(330, 80), new Color(0.2f, 0.65f, 0.35f));
            Button shopTitleBtn = CreateTMPButton(shopPanel.transform, "BackToTitleButton", "타이틀로 돌아가기", new Vector2(190, -230), new Vector2(330, 80), new Color(0.35f, 0.38f, 0.45f));

            GameObject ctrlGo = new GameObject("ShopSceneController");
            ShopSceneController ctrl = ctrlGo.AddComponent<ShopSceneController>();
            ctrl.goldText = shopGoldTxt;
            ctrl.currentStatsText = shopStatsTxt;
            ctrl.upgradeDamageButton = upgDmgBtn;
            ctrl.upgradeDamageText = upgDmgBtn.GetComponentInChildren<TMP_Text>();
            ctrl.upgradeMagazineButton = upgMagBtn;
            ctrl.upgradeMagazineText = upgMagBtn.GetComponentInChildren<TMP_Text>();
            ctrl.pistolButton = pistolBtn;
            ctrl.pistolButtonText = pistolBtn.GetComponentInChildren<TMP_Text>();
            ctrl.shotgunButton = shotgunBtn;
            ctrl.shotgunButtonText = shotgunBtn.GetComponentInChildren<TMP_Text>();
            ctrl.autoRifleButton = rifleBtn;
            ctrl.autoRifleButtonText = rifleBtn.GetComponentInChildren<TMP_Text>();
            ctrl.nextRoundButton = nextRoundBtn;
            ctrl.backToTitleButton = shopTitleBtn;

            EditorSceneManager.SaveScene(scene, savePath);
        }

        private static void SetupCameraAndEventSystem(Color bgColor)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = bgColor;
            camGo.AddComponent<AudioListener>();

            GameObject eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<InputSystemUIInputModule>();
        }

        private static Canvas CreateMainCanvas()
        {
            GameObject canvasGo = new GameObject("MainCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGo.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static GameObject CreatePanel(Transform parent, string name, Color bgColor)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Image img = go.AddComponent<Image>();
            img.color = bgColor;
            return go;
        }

        private static TMP_Text CreateTMPText(Transform parent, string name, string content, float fontSize, Vector2 anchoredPos, Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = content;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            return tmp;
        }

        private static Button CreateTMPButton(Transform parent, string name, string label, Vector2 anchoredPos, Vector2 size, Color btnColor)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            Image img = go.AddComponent<Image>();
            img.color = btnColor;

            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;

            CreateTMPText(go.transform, "Label", label, 26, Vector2.zero, size - new Vector2(20, 10));
            return btn;
        }

        private static Slider CreateSlider(Transform parent, string name, Vector2 anchoredPos, Vector2 size, float min, float max, float defaultVal)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            Slider slider = go.AddComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = defaultVal;

            GameObject bg = new GameObject("Background");
            bg.transform.SetParent(go.transform, false);
            RectTransform bgRt = bg.AddComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            bg.AddComponent<Image>().color = new Color(0.25f, 0.25f, 0.3f);

            GameObject handleArea = new GameObject("Handle Slide Area");
            handleArea.transform.SetParent(go.transform, false);
            RectTransform haRt = handleArea.AddComponent<RectTransform>();
            haRt.anchorMin = Vector2.zero;
            haRt.anchorMax = Vector2.one;
            haRt.offsetMin = Vector2.zero;
            haRt.offsetMax = Vector2.zero;

            GameObject handle = new GameObject("Handle");
            handle.transform.SetParent(handleArea.transform, false);
            RectTransform hRt = handle.AddComponent<RectTransform>();
            hRt.sizeDelta = new Vector2(24, 36);
            Image hImg = handle.AddComponent<Image>();
            hImg.color = Color.white;

            slider.targetGraphic = hImg;
            slider.handleRect = hRt;
            return slider;
        }
    }
}
#endif
