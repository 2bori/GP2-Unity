#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using TMPro;
using System.IO;
using System.Collections.Generic;

public class GameSceneBuilderEditor : EditorWindow
{
    [MenuItem("Tools/Build 5-Wave Shooter Scenes & Prefabs")]
    public static void BuildAll()
    {
        if (!Directory.Exists("Assets/Prefabs")) Directory.CreateDirectory("Assets/Prefabs");
        if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");

        GameObject bulletPrefab = CreateBulletPrefab();
        GameObject enemyPrefab = CreateEnemyPrefab("Enemy", Color.red, 1.0f, 30f, 3.5f, 15, 10);
        GameObject bossPrefab = CreateEnemyPrefab("Boss", new Color(0.6f, 0f, 0.8f), 2.8f, 450f, 2.2f, 200, 25);

        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>
        {
            CreateTitleScene(),
            CreateGameScene(bulletPrefab, enemyPrefab, bossPrefab),
            CreateShopScene(),
            CreateResultScene()
        };

        EditorBuildSettings.scenes = buildScenes.ToArray();
        EditorSceneManager.OpenScene("Assets/Scenes/TitleScene.unity");
        EditorUtility.DisplayDialog("빌드 완료", "Title, Game, Shop, Result 4개 씬과 프리팹이 생성되고 Build Settings에 등록되었습니다.", "확인");
    }

    private static GameObject CreateBulletPrefab()
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Bullet";
        go.transform.localScale = Vector3.one * 0.3f;
        go.GetComponent<SphereCollider>().isTrigger = true;
        var rb = go.AddComponent<Rigidbody>();
        rb.useGravity = false;
        go.AddComponent<Projectile>();

        var mat = new Material(Shader.Find("Standard")) { color = Color.yellow };
        AssetDatabase.CreateAsset(mat, "Assets/Prefabs/BulletMat.mat");
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Bullet.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CreateEnemyPrefab(string name, Color color, float scale, float hp, float speed, int reward, int dmg)
    {
        GameObject go = GameObject.CreatePrimitive(dmg > 15 ? PrimitiveType.Cube : PrimitiveType.Capsule);
        go.name = name;
        go.transform.localScale = Vector3.one * scale;
        var rb = go.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;

        var ai = go.AddComponent<EnemyAI>();
        ai.baseSpeed = speed;
        ai.contactDamage = dmg;

        var health = go.AddComponent<EnemyHealth>();
        health.baseHp = hp;
        health.baseGoldReward = reward;

        var mat = new Material(Shader.Find("Standard")) { color = color };
        AssetDatabase.CreateAsset(mat, $"Assets/Prefabs/{name}Mat.mat");
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, $"Assets/Prefabs/{name}.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static EditorBuildSettingsScene CreateTitleScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        CreateEventSystem();

        GameObject bootObj = new GameObject("GameBootstrap");
        bootObj.AddComponent<GameBootstrap>();

        Canvas canvas = CreateCanvas();
        CreateTMPText(canvas.transform, "TitleText", "5-WAVE SURVIVAL SHOOTER", 54, new Vector2(0, 120));
        Button startBtn = CreateTMPButton(canvas.transform, "StartButton", "GAME START", new Vector2(0, -40), new Vector2(260, 70));

        var ui = canvas.gameObject.AddComponent<TitleSceneUI>();
        ui.startButton = startBtn;

        string path = "Assets/Scenes/TitleScene.unity";
        EditorSceneManager.SaveScene(scene, path);
        return new EditorBuildSettingsScene(path, true);
    }

    private static EditorBuildSettingsScene CreateGameScene(GameObject bullet, GameObject enemy, GameObject boss)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        CreateEventSystem();

        Camera.main.transform.position = new Vector3(0, 18, -10);
        Camera.main.transform.rotation = Quaternion.Euler(60, 0, 0);

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(4, 1, 4);
        var gMat = new Material(Shader.Find("Standard")) { color = new Color(0.18f, 0.2f, 0.22f) };
        AssetDatabase.CreateAsset(gMat, "Assets/Prefabs/GroundMat.mat");
        ground.GetComponent<MeshRenderer>().sharedMaterial = gMat;

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0, 1, 0);
        var rb = player.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;

        var pMat = new Material(Shader.Find("Standard")) { color = Color.cyan };
        AssetDatabase.CreateAsset(pMat, "Assets/Prefabs/PlayerMat.mat");
        player.GetComponent<MeshRenderer>().sharedMaterial = pMat;

        GameObject gun = GameObject.CreatePrimitive(PrimitiveType.Cube);
        gun.name = "GunBarrel";
        gun.transform.SetParent(player.transform);
        gun.transform.localPosition = new Vector3(0, 0.2f, 0.7f);
        gun.transform.localScale = new Vector3(0.25f, 0.25f, 0.8f);
        Object.DestroyImmediate(gun.GetComponent<BoxCollider>());

        player.AddComponent<PlayerInputHandler>();
        player.AddComponent<PlayerMovement>();
        player.AddComponent<PlayerHealth>();
        var weapon = player.AddComponent<PlayerWeapon>();
        weapon.bulletPrefab = bullet;
        weapon.firePoint = gun.transform;

        GameObject spawnerObj = new GameObject("WaveSpawner");
        var spawner = spawnerObj.AddComponent<WaveSpawner>();
        spawner.enemyPrefab = enemy;
        spawner.bossPrefab = boss;

        Canvas canvas = CreateCanvas();
        var waveTxt = CreateTMPText(canvas.transform, "WaveText", "WAVE 1 / 5", 32, new Vector2(-380, 260));
        var goldTxt = CreateTMPText(canvas.transform, "GoldText", "GOLD: 0", 32, new Vector2(380, 260));
        var hpTxt = CreateTMPText(canvas.transform, "HpText", "HP: 100", 32, new Vector2(-380, 210));
        var infoTxt = CreateTMPText(canvas.transform, "InfoText", "", 36, new Vector2(0, 180));

        var gameUI = canvas.gameObject.AddComponent<GameSceneUI>();
        gameUI.waveText = waveTxt;
        gameUI.goldText = goldTxt;
        gameUI.hpText = hpTxt;
        gameUI.centerBannerText = infoTxt;

        string path = "Assets/Scenes/GameScene.unity";
        EditorSceneManager.SaveScene(scene, path);
        return new EditorBuildSettingsScene(path, true);
    }

    private static EditorBuildSettingsScene CreateShopScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        CreateEventSystem();

        Canvas canvas = CreateCanvas();
        CreateTMPText(canvas.transform, "ShopTitle", "WEAPON UPGRADE SHOP", 48, new Vector2(0, 200));
        var goldTxt = CreateTMPText(canvas.transform, "GoldText", "GOLD: 0", 34, new Vector2(0, 130));
        var statsTxt = CreateTMPText(canvas.transform, "StatsText", "DMG Lv.1 | SPD Lv.1", 28, new Vector2(0, 70));

        Button dmgBtn = CreateTMPButton(canvas.transform, "UpgradeDmgBtn", "UPGRADE DAMAGE (50G)", new Vector2(-180, -20), new Vector2(320, 70));
        Button spdBtn = CreateTMPButton(canvas.transform, "UpgradeSpdBtn", "UPGRADE FIRE RATE (50G)", new Vector2(180, -20), new Vector2(320, 70));
        Button nextBtn = CreateTMPButton(canvas.transform, "NextWaveBtn", "NEXT WAVE ->", new Vector2(0, -150), new Vector2(280, 70));

        var shopUI = canvas.gameObject.AddComponent<ShopSceneUI>();
        shopUI.goldText = goldTxt;
        shopUI.statsText = statsTxt;
        shopUI.upgradeDamageBtn = dmgBtn;
        shopUI.upgradeFireRateBtn = spdBtn;
        shopUI.nextWaveBtn = nextBtn;

        string path = "Assets/Scenes/ShopScene.unity";
        EditorSceneManager.SaveScene(scene, path);
        return new EditorBuildSettingsScene(path, true);
    }

    private static EditorBuildSettingsScene CreateResultScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        CreateEventSystem();

        Canvas canvas = CreateCanvas();
        var resultTxt = CreateTMPText(canvas.transform, "ResultText", "VICTORY!", 60, new Vector2(0, 120));
        var summaryTxt = CreateTMPText(canvas.transform, "SummaryText", "Reached Wave: 5", 32, new Vector2(0, 30));
        Button retryBtn = CreateTMPButton(canvas.transform, "RetryBtn", "BACK TO TITLE", new Vector2(0, -100), new Vector2(280, 70));

        var resUI = canvas.gameObject.AddComponent<ResultSceneUI>();
        resUI.resultTitleText = resultTxt;
        resUI.summaryText = summaryTxt;
        resUI.titleButton = retryBtn;

        string path = "Assets/Scenes/ResultScene.unity";
        EditorSceneManager.SaveScene(scene, path);
        return new EditorBuildSettingsScene(path, true);
    }

    private static void CreateEventSystem()
    {
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<InputSystemUIInputModule>();
    }

    private static Canvas CreateCanvas()
    {
        GameObject cObj = new GameObject("Canvas");
        Canvas c = cObj.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = cObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        cObj.AddComponent<GraphicRaycaster>();
        return c;
    }

    private static TextMeshProUGUI CreateTMPText(Transform parent, string name, string text, int fontSize, Vector2 pos)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(800, 100);
        rt.anchoredPosition = pos;
        return tmp;
    }

    private static Button CreateTMPButton(Transform parent, string name, string label, Vector2 pos, Vector2 size)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);
        var img = btnObj.AddComponent<Image>();
        img.color = new Color(0.2f, 0.5f, 0.8f);
        var btn = btnObj.AddComponent<Button>();

        var rt = btnObj.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;

        var txt = CreateTMPText(btnObj.transform, "Label", label, 24, Vector2.zero);
        txt.GetComponent<RectTransform>().sizeDelta = size;
        return btn;
    }
}
#endif
