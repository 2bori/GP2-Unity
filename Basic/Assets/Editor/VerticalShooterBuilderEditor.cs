using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

public class VerticalShooterBuilderEditor : EditorWindow
{
    private const string PrefabFolderPath = "Assets/GeneratedVFXPrefabs";

    [MenuItem("Tools/Build 2D Vertical Shooter Scene (TMP UI + VFX + Juice)")]
    public static void BuildVerticalShooterScene()
    {
        GameObject pPlayerHit = LoadVFXPrefab("VFX_01_PlayerHit");
        GameObject pEnemyHit = LoadVFXPrefab("VFX_02_EnemyHit");
        GameObject pEnemyDestroy = LoadVFXPrefab("VFX_03_EnemyDestroy");
        GameObject pMeleeSlash = LoadVFXPrefab("VFX_04_MeleeSlash");
        GameObject pFireball = LoadVFXPrefab("VFX_05_FireballProjectile");
        GameObject pExplosion = LoadVFXPrefab("VFX_06_AreaExplosion");
        GameObject pBuffAura = LoadVFXPrefab("VFX_07_BuffAura");
        GameObject pLinearLaser = LoadVFXPrefab("VFX_08_LinearLaser");
        GameObject pShockwave = LoadVFXPrefab("VFX_09_ShockwaveRing");
        GameObject pWarning = LoadVFXPrefab("VFX_10_WarningCircle");

        if (pFireball == null || pMeleeSlash == null)
        {
            Debug.LogError("Assets/GeneratedVFXPrefabs 폴더에 VFX 프리팹이 없습니다. 먼저 'Tools > Build 2D SideView Combat & Save Prefabs'를 실행해 프리팹을 생성하세요.");
            return;
        }

        Material spriteLitMat = GetSpriteLitDefaultMaterial();
        Sprite squareSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.orthographic = true;
            mainCam.orthographicSize = 5.0f;
            mainCam.backgroundColor = new Color(0.06f, 0.08f, 0.13f, 1f);
            mainCam.transform.position = new Vector3(0f, 0f, -10f);
        }

        GameObject root = new GameObject("=== 2D_Vertical_Shooter_Game ===");
        Undo.RegisterCreatedObjectUndo(root, "Build 2D Vertical Shooter");

        CreateStarfieldBackground(root.transform, spriteLitMat);

        GameObject playerGo = new GameObject("Player_Starfighter");
        playerGo.transform.SetParent(root.transform);
        playerGo.transform.position = new Vector3(0f, -3.5f, 0f);
        playerGo.transform.localScale = new Vector3(0.75f, 0.9f, 1f);

        SpriteRenderer pSr = playerGo.AddComponent<SpriteRenderer>();
        pSr.sprite = squareSprite;
        pSr.material = spriteLitMat;
        pSr.color = new Color(0.2f, 0.8f, 1f, 1f);
        pSr.sortingOrder = 10;

        Rigidbody2D rb = playerGo.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        BoxCollider2D pCol = playerGo.AddComponent<BoxCollider2D>();
        pCol.isTrigger = true;
        pCol.size = new Vector2(0.7f, 0.7f);

        VerticalShooterPlayer playerCtrl = playerGo.AddComponent<VerticalShooterPlayer>();
        playerCtrl.playerHitVfx = pPlayerHit;
        playerCtrl.playerDestroyVfx = pEnemyDestroy;
        playerCtrl.fireballProjectileVfx = pFireball;
        playerCtrl.meleeSlashVfx = pMeleeSlash;
        playerCtrl.linearLaserVfx = pLinearLaser;
        playerCtrl.areaExplosionVfx = pExplosion;
        playerCtrl.warningCircleVfx = pWarning;
        playerCtrl.buffAuraVfx = pBuffAura;

        GameObject gmGo = new GameObject("VerticalShooterGameManager");
        gmGo.transform.SetParent(root.transform);
        VerticalShooterGameManager gm = gmGo.AddComponent<VerticalShooterGameManager>();
        gm.spriteLitMat = spriteLitMat;
        gm.squareSprite = squareSprite;
        gm.enemyHitVfx = pEnemyHit;
        gm.enemyDestroyVfx = pEnemyDestroy;
        gm.shockwaveRingVfx = pShockwave;
        gm.enemyBulletVfx = pFireball;

        GameObject juiceGo = new GameObject("VerticalShooterJuiceManager");
        juiceGo.transform.SetParent(root.transform);
        juiceGo.AddComponent<VerticalShooterJuiceManager>();

        BuildPureTextAndImageUI(root.transform, squareSprite, gm);

        Selection.activeGameObject = root;
        Debug.Log("2D Vertical Shooter scene with Game Juice, TMP UI, and VFX Prefabs built successfully!");
    }

    private static void BuildPureTextAndImageUI(Transform parent, Sprite uiSprite, VerticalShooterGameManager gm)
    {
        GameObject canvasGo = new GameObject("HUD_Canvas_TMP_Only");
        canvasGo.transform.SetParent(parent);
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        gm.scoreText = CreateTMPText("Score_TMP", canvasGo.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -35f), new Vector2(450f, 50f), "SCORE  000000", 34, TextAlignmentOptions.Left, Color.white);
        gm.waveText = CreateTMPText("Wave_TMP", canvasGo.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -85f), new Vector2(450f, 45f), "WAVE 1 / 3", 26, TextAlignmentOptions.Left, new Color(0.4f, 0.85f, 1f, 1f));
        gm.comboText = CreateTMPText("Combo_TMP", canvasGo.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -135f), new Vector2(450f, 45f), "", 28, TextAlignmentOptions.Left, new Color(1f, 0.85f, 0.25f, 1f));

        GameObject bossRoot = new GameObject("BossHP_Group");
        bossRoot.transform.SetParent(canvasGo.transform, false);
        RectTransform bossRect = bossRoot.AddComponent<RectTransform>();
        bossRect.anchorMin = new Vector2(0.5f, 1f);
        bossRect.anchorMax = new Vector2(0.5f, 1f);
        bossRect.pivot = new Vector2(0.5f, 1f);
        bossRect.anchoredPosition = new Vector2(0f, -35f);
        bossRect.sizeDelta = new Vector2(640f, 70f);
        gm.bossHpRoot = bossRoot;

        gm.bossNameText = CreateTMPText("BossName_TMP", bossRoot.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 0f), new Vector2(640f, 32f), "CORE DREADNOUGHT", 24, TextAlignmentOptions.Center, new Color(1f, 0.35f, 0.45f, 1f));

        Image bossBg = CreateUIImage("BossHP_BG", bossRoot.transform, uiSprite, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 6f), new Vector2(640f, 22f), new Color(0.15f, 0.15f, 0.2f, 0.85f));
        gm.bossHpFillImage = CreateFilledBarImage("BossHP_Fill", bossBg.transform, uiSprite, new Color(0.95f, 0.2f, 0.35f, 1f));

        Image hpBg = CreateUIImage("PlayerHP_BG", canvasGo.transform, uiSprite, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(40f, 40f), new Vector2(360f, 24f), new Color(0.15f, 0.18f, 0.25f, 0.85f));
        gm.playerHpFillImage = CreateFilledBarImage("PlayerHP_Fill", hpBg.transform, uiSprite, new Color(0.2f, 0.85f, 1f, 1f));
        gm.playerHpText = CreateTMPText("PlayerHP_TMP", canvasGo.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(40f, 70f), new Vector2(360f, 36f), "SHIELD  100 / 100", 24, TextAlignmentOptions.Left, Color.white);

        string controlsHint = "[WASD / ARROWS] MOVE\n[J / Z] FIREBALL   [K / X] BLADE WAVE\n[L / C] LASER   [U / V] BOMB   [I / B] BUFF";
        CreateTMPText("ControlsHint_TMP", canvasGo.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-40f, 40f), new Vector2(560f, 110f),
            controlsHint,
            20, TextAlignmentOptions.Right, new Color(0.75f, 0.82f, 0.9f, 0.9f));

        Image bannerPanel = CreateUIImage("CenterBanner_Panel", canvasGo.transform, uiSprite, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(820f, 180f), new Color(0.05f, 0.07f, 0.12f, 0.82f));
        gm.centerBannerRoot = bannerPanel.gameObject;
        gm.centerBannerText = CreateTMPText("CenterTitle_TMP", bannerPanel.transform, new Vector2(0.5f, 0.65f), new Vector2(0.5f, 0.65f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(780f, 70f), "WAVE 1", 48, TextAlignmentOptions.Center, new Color(1f, 0.85f, 0.3f, 1f));
        gm.subBannerText = CreateTMPText("CenterSub_TMP", bannerPanel.transform, new Vector2(0.5f, 0.28f), new Vector2(0.5f, 0.28f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(780f, 45f), "DEFEAT ALL HOSTILES", 26, TextAlignmentOptions.Center, Color.white);
    }

    private static TextMeshProUGUI CreateTMPText(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size, string content, float fontSize, TextAlignmentOptions align, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.alignment = align;
        tmp.color = color;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static Image CreateUIImage(string name, Transform parent, Sprite sprite, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    private static Image CreateFilledBarImage(string name, Transform parent, Sprite sprite, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(3f, 3f);
        rt.offsetMax = new Vector2(-3f, -3f);

        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Filled;
        img.fillMethod = Image.FillMethod.Horizontal;
        img.fillOrigin = (int)Image.OriginHorizontal.Left;
        img.fillAmount = 1f;
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    private static void CreateStarfieldBackground(Transform parent, Material mat)
    {
        GameObject bgGo = new GameObject("Starfield_Scroll_VFX");
        bgGo.transform.SetParent(parent);
        bgGo.transform.position = new Vector3(0f, 5.5f, 2f);

        ParticleSystem ps = bgGo.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.startLifetime = 4.5f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.8f, 4.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.08f);
        main.startColor = new Color(0.75f, 0.85f, 1f, 0.65f);

        var emission = ps.emission;
        emission.rateOverTime = 24f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(9f, 0.2f, 1f);
        shape.rotation = new Vector3(90f, 0f, 0f);

        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.y = -3.0f;

        var renderer = bgGo.GetComponent<ParticleSystemRenderer>();
        renderer.material = mat;
        renderer.sortingOrder = -10;
    }

    private static GameObject LoadVFXPrefab(string prefabName)
    {
        return AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabFolderPath}/{prefabName}.prefab");
    }

    private static Material GetSpriteLitDefaultMaterial()
    {
        string[] guids = AssetDatabase.FindAssets("Sprite-Lit-Default t:Material");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material foundMat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (foundMat != null && foundMat.name == "Sprite-Lit-Default")
                return foundMat;
        }

        Shader litShader = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default");
        if (litShader == null)
            litShader = Shader.Find("Sprites/Default");

        Material newMat = new Material(litShader);
        newMat.name = "Sprite-Lit-Default";
        return newMat;
    }
}
