using UnityEngine;
using UnityEditor;
using System.IO;

public class SkyObstacleGameGenerator : EditorWindow
{
    private static readonly string[] LayerNames = new string[]
    {
        "Far Background",
        "Background",
        "Midground",
        "Playfield",
        "Foreground"
    };

    private const string AssetFolder = "Assets/Generated2DPrimitives";

    [MenuItem("Tools/Generate 2D Sky Obstacle Game")]
    public static void GenerateSkyGame()
    {
        SetupSortingLayers(LayerNames);
        EnsureTagExists("Obstacle");
        EnsureTagExists("Finish");
        EnsureTagExists("Collectible");

        Sprite square = GetOrCreatePrimitiveSprite(PrimitiveShape.Square);
        Sprite circle = GetOrCreatePrimitiveSprite(PrimitiveShape.Circle);
        Sprite triangle = GetOrCreatePrimitiveSprite(PrimitiveShape.Triangle);
        Sprite capsule = GetOrCreatePrimitiveSprite(PrimitiveShape.Capsule);
        Sprite diamond = GetOrCreatePrimitiveSprite(PrimitiveShape.Diamond);

        GameObject root = GameObject.Find("2D_Sky_Game_World");
        if (root != null) Undo.DestroyObjectImmediate(root);

        root = new GameObject("2D_Sky_Game_World");
        Undo.RegisterCreatedObjectUndo(root, "Create High Quality 2D Sky Game");

        Transform camTransform = Camera.main != null ? Camera.main.transform : null;
        float goalX = 125f;

        // 1. FAR BACKGROUND
        GameObject farBg = CreateLayerGroup(root.transform, "1_FarBackground", 0.94f, 0.85f, camTransform);
        CreateSpriteObj(farBg.transform, "Sky_Zenith", square, new Vector3(60f, 5.2f, 0f), new Vector3(180f, 5.5f, 1f), new Color(0.18f, 0.45f, 0.82f), "Far Background", 0);
        CreateSpriteObj(farBg.transform, "Sky_Upper", square, new Vector3(60f, 1.8f, 0f), new Vector3(180f, 4.5f, 1f), new Color(0.32f, 0.64f, 0.94f), "Far Background", 1);
        CreateSpriteObj(farBg.transform, "Sky_Lower", square, new Vector3(60f, -1.6f, 0f), new Vector3(180f, 4.5f, 1f), new Color(0.56f, 0.82f, 0.98f), "Far Background", 2);
        CreateSpriteObj(farBg.transform, "Sky_HorizonGlow", square, new Vector3(60f, -4.8f, 0f), new Vector3(180f, 4.0f, 1f), new Color(0.86f, 0.94f, 1.0f), "Far Background", 3);

        CreateSpriteObj(farBg.transform, "Sun_OuterHalo", circle, new Vector3(9.5f, 3.3f, 0f), new Vector3(7.5f, 7.5f, 1f), new Color(1.0f, 0.96f, 0.78f, 0.14f), "Far Background", 4);
        CreateSpriteObj(farBg.transform, "Sun_InnerHalo", circle, new Vector3(9.5f, 3.3f, 0f), new Vector3(4.4f, 4.4f, 1f), new Color(1.0f, 0.96f, 0.80f, 0.28f), "Far Background", 5);
        CreateSpriteObj(farBg.transform, "Sun_Core", circle, new Vector3(9.5f, 3.3f, 0f), new Vector3(2.3f, 2.3f, 1f), new Color(1.0f, 0.98f, 0.88f, 0.98f), "Far Background", 6);

        for (int i = 0; i < 12; i++)
        {
            CreateSpriteObj(farBg.transform, $"StratosphereStreak_{i}", capsule,
                new Vector3(-6f + i * 14f, Random.Range(1.8f, 4.4f), 0f),
                new Vector3(Random.Range(6.5f, 11.0f), Random.Range(0.35f, 0.65f), 1f),
                new Color(1.0f, 1.0f, 1.0f, 0.35f), "Far Background", 7);
        }

        // 2. BACKGROUND
        GameObject bg = CreateLayerGroup(root.transform, "2_Background", 0.76f, 0.50f, camTransform);
        for (int i = 0; i < 14; i++)
        {
            float x = -4f + i * 11.5f;
            float y = Random.Range(-2.6f, 3.4f);
            CreateCompoundCloud(bg.transform, $"BG_CloudCluster_{i}", capsule, circle, new Vector3(x, y, 0f), Random.Range(0.8f, 1.15f), new Color(0.85f, 0.92f, 0.99f, 0.82f), "Background", 0);

            if (i % 2 == 1)
            {
                CreateFloatingIsland(bg.transform, $"BG_SkySanctuary_{i}", triangle, square,
                    new Vector3(x + 4.5f, Random.Range(-3.0f, -1.2f), 0f),
                    Random.Range(0.75f, 1.1f), "Background", 3);
            }
        }

        // 3. MIDGROUND
        GameObject mg = CreateLayerGroup(root.transform, "3_Midground", 0.46f, 0.25f, camTransform);
        for (int i = 0; i < 18; i++)
        {
            float x = -2f + i * 9.0f;
            float y = (i % 2 == 0) ? Random.Range(-4.2f, -2.5f) : Random.Range(2.8f, 4.3f);
            CreateCompoundCloud(mg.transform, $"MG_Cumulus_{i}", capsule, circle, new Vector3(x, y, 0f), Random.Range(1.0f, 1.4f), new Color(0.97f, 0.99f, 1.0f, 0.94f), "Midground", 1);

            if (i % 4 == 2)
            {
                float bx = x + 3f;
                float by = Random.Range(-0.8f, 1.8f);
                CreateSpriteObj(mg.transform, $"AirBalloon_Body_{i}", circle, new Vector3(bx, by, 0f), new Vector3(0.95f, 1.15f, 1f), new Color(0.92f, 0.52f, 0.45f, 0.85f), "Midground", 4);
                CreateSpriteObj(mg.transform, $"AirBalloon_Basket_{i}", square, new Vector3(bx, by - 0.78f, 0f), new Vector3(0.32f, 0.28f, 1f), new Color(0.45f, 0.34f, 0.28f, 0.85f), "Midground", 4);
            }
        }

        // 4. PLAYFIELD
        GameObject pf = CreateLayerGroup(root.transform, "4_Playfield", 0.0f, 0.0f, camTransform, false);

        // 플레이어 루트는 0도(정방향) 유지, 비주얼 자식 그룹(VisualRoot)만 -90도 회전시켜 기수가 오른쪽(+X)을 향하게 구성
        GameObject player = new GameObject("Player_SkyCraft");
        player.transform.SetParent(pf.transform, false);
        player.transform.position = new Vector3(0f, 0f, 0f);
        player.transform.rotation = Quaternion.identity;

        GameObject visualRoot = new GameObject("VisualRoot");
        visualRoot.transform.SetParent(player.transform, false);
        visualRoot.transform.localPosition = Vector3.zero;
        visualRoot.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);

        CreateSpriteObj(visualRoot.transform, "Fuselage_Body", triangle, Vector3.zero, new Vector3(0.95f, 1.45f, 1f), new Color(0.96f, 0.28f, 0.20f), "Playfield", 10);
        CreateSpriteObj(visualRoot.transform, "Wing_Swept", diamond, new Vector3(0f, -0.18f, 0f), new Vector3(1.85f, 0.55f, 1f), new Color(0.82f, 0.18f, 0.14f), "Playfield", 9);
        CreateSpriteObj(visualRoot.transform, "Cockpit_Canopy", capsule, new Vector3(0f, 0.12f, 0f), new Vector3(0.32f, 0.52f, 1f), new Color(0.55f, 0.90f, 1.0f), "Playfield", 11);
        CreateSpriteObj(visualRoot.transform, "Engine_Flame", triangle, new Vector3(0f, -0.82f, 0f), new Vector3(0.38f, -0.55f, 1f), new Color(1.0f, 0.78f, 0.18f), "Playfield", 8);

        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        BoxCollider2D boxCol = player.AddComponent<BoxCollider2D>();
        boxCol.isTrigger = true;
        boxCol.size = new Vector2(1.25f, 0.65f);

        SkyFlightController controller = player.AddComponent<SkyFlightController>();
        controller.Setup(camTransform, goalX);

        // 상하 고도 경계선
        for (float gx = -5f; gx <= goalX + 15f; gx += 4.5f)
        {
            CreateSpriteObj(pf.transform, "UpperWindLine", capsule, new Vector3(gx, 4.55f, 0f), new Vector3(2.2f, 0.08f, 1f), new Color(1f, 1f, 1f, 0.45f), "Playfield", 1);
            CreateSpriteObj(pf.transform, "LowerWindLine", capsule, new Vector3(gx + 2.2f, -4.55f, 0f), new Vector3(2.2f, 0.08f, 1f), new Color(1f, 1f, 1f, 0.45f), "Playfield", 1);
        }

        // 장애물 & 별 조각 코스
        int step = 0;
        for (float x = 15f; x <= 114f; x += 7.0f)
        {
            step++;
            int pattern = step % 4;

            if (pattern == 1)
            {
                float mineY = (step % 2 == 0) ? 1.5f : -1.5f;
                CreateStormMine(pf.transform, $"StormMine_{step}", diamond, circle, new Vector3(x, mineY, 0f), 1.4f, 2.1f, 95f, step * 0.7f);
                CreateStarPickup(pf.transform, $"Star_{step}", diamond, circle, new Vector3(x, -mineY * 0.9f, 0f));
            }
            else if (pattern == 2)
            {
                CreateEnergyPillar(pf.transform, $"ThunderPillar_{step}", capsule, diamond, new Vector3(x, 0f, 0f), 2.3f, 1.9f, step * 1.1f);
                CreateStarPickup(pf.transform, $"Star_{step}_A", diamond, circle, new Vector3(x - 2.2f, 0f, 0f));
                CreateStarPickup(pf.transform, $"Star_{step}_B", diamond, circle, new Vector3(x + 2.2f, 0f, 0f));
            }
            else if (pattern == 3)
            {
                float gapY = Mathf.Sin(step * 0.9f) * 1.7f;
                CreateStormCloudClusterObstacle(pf.transform, $"UpperStormRock_{step}", circle, new Vector3(x, gapY + 3.2f, 0f), 1.15f);
                CreateStormCloudClusterObstacle(pf.transform, $"LowerStormRock_{step}", circle, new Vector3(x, gapY - 3.2f, 0f), 1.15f);
                CreateStarPickup(pf.transform, $"Star_Gate_{step}", diamond, circle, new Vector3(x, gapY, 0f));
            }
            else
            {
                CreateStormMine(pf.transform, $"TwinMineTop_{step}", diamond, circle, new Vector3(x, 2.2f, 0f), 0.8f, 2.6f, -120f, step);
                CreateStormMine(pf.transform, $"TwinMineBot_{step}", diamond, circle, new Vector3(x + 2.5f, -2.2f, 0f), 0.8f, 2.6f, 120f, step + 1.5f);
                CreateStarPickup(pf.transform, $"Star_Mid_{step}", diamond, circle, new Vector3(x + 1.25f, 0f, 0f));
            }
        }

        CreateGoalArch(pf.transform, new Vector3(goalX, 0f, 0f), square, diamond, circle);

        // 5. FOREGROUND
        GameObject fg = CreateLayerGroup(root.transform, "5_Foreground", -0.38f, -0.15f, camTransform);
        for (int i = 0; i < 20; i++)
        {
            float x = i * 9.5f;
            float y = (i % 2 == 0) ? 4.4f : -4.4f;
            CreateSpriteObj(fg.transform, $"FG_CloudEdge_{i}", capsule,
                new Vector3(x, y, 0f),
                new Vector3(7.5f, 2.1f, 1f),
                new Color(1.0f, 1.0f, 1.0f, 0.24f), "Foreground", 0);

            if (i % 2 == 0)
            {
                CreateSpriteObj(fg.transform, $"FG_SpeedWind_{i}", capsule,
                    new Vector3(x + 3.5f, Random.Range(-3.2f, 3.2f), 0f),
                    new Vector3(3.8f, 0.05f, 1f),
                    new Color(1.0f, 1.0f, 1.0f, 0.30f), "Foreground", 1);
            }
        }

        Selection.activeGameObject = player;
        Debug.Log("[Sky Obstacle Game] 기수 오른쪽(+X) 고정 및 가로 스크롤 구조로 재생성되었습니다!");
    }

    private static void CreateCompoundCloud(Transform parent, string name, Sprite capsule, Sprite circle, Vector3 pos, float scaleMult, Color color, string layer, int baseOrder)
    {
        GameObject group = new GameObject(name);
        group.transform.SetParent(parent, false);
        group.transform.localPosition = pos;
        group.transform.localScale = Vector3.one * scaleMult;

        Color shadowColor = new Color(color.r * 0.86f, color.g * 0.90f, color.b * 0.96f, color.a);
        CreateSpriteObj(group.transform, "BaseShadow", capsule, new Vector3(0f, -0.22f, 0f), new Vector3(4.2f, 0.85f, 1f), shadowColor, layer, baseOrder);
        CreateSpriteObj(group.transform, "BodyMain", capsule, new Vector3(0f, 0f, 0f), new Vector3(4.4f, 0.95f, 1f), color, layer, baseOrder + 1);
        CreateSpriteObj(group.transform, "PuffCenter", circle, new Vector3(-0.2f, 0.42f, 0f), new Vector3(1.85f, 1.55f, 1f), color, layer, baseOrder + 2);
        CreateSpriteObj(group.transform, "PuffLeft", circle, new Vector3(-1.15f, 0.25f, 0f), new Vector3(1.35f, 1.15f, 1f), color, layer, baseOrder + 2);
        CreateSpriteObj(group.transform, "PuffRight", circle, new Vector3(0.95f, 0.22f, 0f), new Vector3(1.45f, 1.20f, 1f), color, layer, baseOrder + 2);
    }

    private static void CreateFloatingIsland(Transform parent, string name, Sprite triangle, Sprite square, Vector3 pos, float scaleMult, string layer, int baseOrder)
    {
        GameObject island = new GameObject(name);
        island.transform.SetParent(parent, false);
        island.transform.localPosition = pos;
        island.transform.localScale = Vector3.one * scaleMult;

        CreateSpriteObj(island.transform, "RockBase", triangle, new Vector3(0f, -1.1f, 0f), new Vector3(4.2f, -2.4f, 1f), new Color(0.46f, 0.56f, 0.72f, 0.9f), layer, baseOrder);
        CreateSpriteObj(island.transform, "GrassTop", square, new Vector3(0f, 0.12f, 0f), new Vector3(4.3f, 0.28f, 1f), new Color(0.45f, 0.72f, 0.65f, 0.92f), layer, baseOrder + 1);
        CreateSpriteObj(island.transform, "RuinTower", square, new Vector3(-0.6f, 0.85f, 0f), new Vector3(0.45f, 1.2f, 1f), new Color(0.82f, 0.88f, 0.95f, 0.85f), layer, baseOrder + 2);
        CreateSpriteObj(island.transform, "RuinSpire", triangle, new Vector3(-0.6f, 1.75f, 0f), new Vector3(0.65f, 0.65f, 1f), new Color(0.75f, 0.84f, 0.94f, 0.85f), layer, baseOrder + 2);
    }

    private static void CreateStormMine(Transform parent, string name, Sprite diamond, Sprite circle, Vector3 pos, float ampY, float speed, float rotSpeed, float phase)
    {
        GameObject mine = CreateSpriteObj(parent, name, diamond, pos, new Vector3(1.55f, 1.55f, 1f), new Color(0.18f, 0.20f, 0.28f), "Playfield", 4);
        mine.tag = "Obstacle";

        CreateSpriteObj(mine.transform, "InnerSpikes", diamond, Vector3.zero, new Vector3(0.72f, 0.72f, 1f), new Color(0.35f, 0.22f, 0.35f), "Playfield", 5).transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        CreateSpriteObj(mine.transform, "DangerCore", circle, Vector3.zero, new Vector3(0.35f, 0.35f, 1f), new Color(1.0f, 0.25f, 0.25f), "Playfield", 6);

        PolygonCollider2D col = mine.AddComponent<PolygonCollider2D>();
        col.isTrigger = true;
        SkyObstacleMover mover = mine.AddComponent<SkyObstacleMover>();
        mover.Configure(ampY, speed, rotSpeed, phase);
    }

    private static void CreateEnergyPillar(Transform parent, string name, Sprite capsule, Sprite diamond, Vector3 pos, float ampY, float speed, float phase)
    {
        GameObject pillar = CreateSpriteObj(parent, name, capsule, pos, new Vector3(2.9f, 0.75f, 1f), new Color(0.26f, 0.22f, 0.44f), "Playfield", 4);
        pillar.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
        pillar.tag = "Obstacle";

        CreateSpriteObj(pillar.transform, "EnergyCore", capsule, Vector3.zero, new Vector3(0.85f, 0.35f, 1f), new Color(0.65f, 0.45f, 1.0f), "Playfield", 5);
        CreateSpriteObj(pillar.transform, "CapA", diamond, new Vector3(0.45f, 0f, 0f), new Vector3(0.28f, 1.35f, 1f), new Color(0.85f, 0.75f, 1.0f), "Playfield", 6);
        CreateSpriteObj(pillar.transform, "CapB", diamond, new Vector3(-0.45f, 0f, 0f), new Vector3(0.28f, 1.35f, 1f), new Color(0.85f, 0.75f, 1.0f), "Playfield", 6);

        CapsuleCollider2D col = pillar.AddComponent<CapsuleCollider2D>();
        col.isTrigger = true;
        SkyObstacleMover mover = pillar.AddComponent<SkyObstacleMover>();
        mover.Configure(ampY, speed, 0f, phase);
    }

    private static void CreateStormCloudClusterObstacle(Transform parent, string name, Sprite circle, Vector3 pos, float scaleMult)
    {
        GameObject rock = CreateSpriteObj(parent, name, circle, pos, new Vector3(2.5f * scaleMult, 2.5f * scaleMult, 1f), new Color(0.22f, 0.25f, 0.34f), "Playfield", 4);
        rock.tag = "Obstacle";

        CreateSpriteObj(rock.transform, "SubLobe1", circle, new Vector3(-0.32f, -0.15f, 0f), new Vector3(0.75f, 0.75f, 1f), new Color(0.16f, 0.18f, 0.26f), "Playfield", 5);
        CreateSpriteObj(rock.transform, "SubLobe2", circle, new Vector3(0.32f, 0.12f, 0f), new Vector3(0.70f, 0.70f, 1f), new Color(0.28f, 0.32f, 0.42f), "Playfield", 5);

        CircleCollider2D col = rock.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
    }

    private static void CreateStarPickup(Transform parent, string name, Sprite diamond, Sprite circle, Vector3 pos)
    {
        GameObject star = CreateSpriteObj(parent, name, diamond, pos, new Vector3(0.55f, 0.75f, 1f), new Color(1.0f, 0.88f, 0.20f), "Playfield", 7);
        star.tag = "Collectible";

        CreateSpriteObj(star.transform, "StarGlow", circle, Vector3.zero, new Vector3(1.6f, 1.2f, 1f), new Color(1.0f, 0.95f, 0.55f, 0.35f), "Playfield", 6);

        CircleCollider2D col = star.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.6f;

        SkyObstacleMover bob = star.AddComponent<SkyObstacleMover>();
        bob.Configure(0.22f, 3.5f, 0f, pos.x * 0.5f);
    }

    private static void CreateGoalArch(Transform parent, Vector3 pos, Sprite square, Sprite diamond, Sprite circle)
    {
        GameObject goal = CreateSpriteObj(parent, "Goal_SkyGate", square, pos, new Vector3(1.6f, 8.2f, 1f), new Color(1.0f, 0.85f, 0.25f, 0.25f), "Playfield", 3);
        goal.tag = "Finish";
        BoxCollider2D col = goal.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        CreateSpriteObj(goal.transform, "TopPillar", square, new Vector3(0f, 0.44f, 0f), new Vector3(1.3f, 0.12f, 1f), new Color(1.0f, 0.82f, 0.18f), "Playfield", 5);
        CreateSpriteObj(goal.transform, "BotPillar", square, new Vector3(0f, -0.44f, 0f), new Vector3(1.3f, 0.12f, 1f), new Color(1.0f, 0.82f, 0.18f), "Playfield", 5);
        CreateSpriteObj(goal.transform, "CenterBeacon", diamond, Vector3.zero, new Vector3(1.4f, 0.55f, 1f), new Color(1.0f, 0.96f, 0.65f, 0.75f), "Playfield", 4);
        CreateSpriteObj(goal.transform, "PortalHalo", circle, Vector3.zero, new Vector3(2.5f, 0.85f, 1f), new Color(1.0f, 0.92f, 0.45f, 0.22f), "Playfield", 2);
    }

    private static GameObject CreateLayerGroup(Transform parent, string name, float parallaxX, float parallaxY, Transform cam, bool addParallax = true)
    {
        GameObject group = new GameObject(name);
        group.transform.SetParent(parent, false);
        if (addParallax)
        {
            ParallaxLayer parallax = group.AddComponent<ParallaxLayer>();
            parallax.Initialize(parallaxX, parallaxY, cam);
        }
        return group;
    }

    private static GameObject CreateSpriteObj(Transform parent, string name, Sprite sprite, Vector3 pos, Vector3 scale, Color color, string sortingLayerName, int sortingOrder)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = pos;
        obj.transform.localScale = scale;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingLayerName = sortingLayerName;
        sr.sortingOrder = sortingOrder;

        return obj;
    }

    private static void SetupSortingLayers(string[] layerNames)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty sortingLayers = tagManager.FindProperty("m_SortingLayers");

        for (int i = 0; i < layerNames.Length; i++)
        {
            string targetName = layerNames[i];
            bool exists = false;
            for (int j = 0; j < sortingLayers.arraySize; j++)
            {
                if (sortingLayers.GetArrayElementAtIndex(j).FindPropertyRelative("name").stringValue == targetName)
                {
                    exists = true;
                    break;
                }
            }
            if (!exists)
            {
                sortingLayers.InsertArrayElementAtIndex(sortingLayers.arraySize);
                SerializedProperty newLayer = sortingLayers.GetArrayElementAtIndex(sortingLayers.arraySize - 1);
                newLayer.FindPropertyRelative("name").stringValue = targetName;
                newLayer.FindPropertyRelative("uniqueID").intValue = Mathf.Abs(targetName.GetHashCode()) + i + 100;
            }
        }
        tagManager.ApplyModifiedProperties();
    }

    private static void EnsureTagExists(string tagName)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == tagName) return;
        }

        tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
        tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tagName;
        tagManager.ApplyModifiedProperties();
    }

    private enum PrimitiveShape { Square, Circle, Triangle, Capsule, Diamond }

    private static Sprite GetOrCreatePrimitiveSprite(PrimitiveShape shape)
    {
        if (!AssetDatabase.IsValidFolder(AssetFolder))
            AssetDatabase.CreateFolder("Assets", "Generated2DPrimitives");

        string pngPath = $"{AssetFolder}/Primitive_{shape}.png";
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(pngPath);
        if (existing != null) return existing;

        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[size * size];
        float half = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = (x + 0.5f - half) / half;
                float ny = (y + 0.5f - half) / half;
                bool inside = false;

                switch (shape)
                {
                    case PrimitiveShape.Square: inside = true; break;
                    case PrimitiveShape.Circle: inside = (nx * nx + ny * ny) <= 1.0f; break;
                    case PrimitiveShape.Triangle:
                        float t = (ny + 1f) * 0.5f;
                        inside = (ny >= -1f && ny <= 1f) && (Mathf.Abs(nx) <= (1f - t));
                        break;
                    case PrimitiveShape.Capsule:
                        float r = 0.5f;
                        float bodyHalfW = 1f - r;
                        if (Mathf.Abs(nx) <= bodyHalfW) inside = Mathf.Abs(ny) <= r;
                        else
                        {
                            float dx = Mathf.Abs(nx) - bodyHalfW;
                            inside = (dx * dx + ny * ny) <= (r * r);
                        }
                        break;
                    case PrimitiveShape.Diamond: inside = (Mathf.Abs(nx) + Mathf.Abs(ny)) <= 1.0f; break;
                }
                pixels[y * size + x] = inside ? Color.white : Color.clear;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        File.WriteAllBytes(pngPath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(pngPath, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = AssetImporter.GetAtPath(pngPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = size;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(pngPath);
    }
}
