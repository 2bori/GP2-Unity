#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System;
using System.Reflection;

public class Combat2DSceneEditorSetup : EditorWindow
{
    private static Sprite cachedSquareSprite;
    private static Sprite cachedCircleSprite;

    [MenuItem("Window/2D RPG 전투 씬 빌더 열기")]
    public static void ShowWindow()
    {
        GetWindow<Combat2DSceneEditorSetup>("2D RPG 씬 빌더");
    }

    [MenuItem("Tools/2D RPG 전투 테스트 씬 자동 구축하기", false, 101)]
    public static void BuildFull2DCombatScene()
    {
        Type playerCtrlType = FindTypeByName("ArmoredPlayer2DController");
        Type monsterCtrlType = FindTypeByName("SimpleMonster2D");
        Type camFollowType = FindTypeByName("CameraFollow2D");

        if (playerCtrlType == null || monsterCtrlType == null)
        {
            EditorUtility.DisplayDialog(
                "스크립트 누락 확인",
                "Assets 폴더 내에 아래 스크립트들이 있는지 확인해 주세요:\n" +
                "- ArmoredPlayer2DController.cs\n" +
                "- SimpleMonster2D.cs\n" +
                "- Combat2DUI.cs\n" +
                "- CameraFollow2D.cs",
                "확인"
            );
            return;
        }

        EnsureSprites();

        // 1. Monster 레이어 확인 및 생성
        int monsterLayer = LayerMask.NameToLayer("Monster");
        if (monsterLayer == -1)
        {
            CreateLayer("Monster");
            monsterLayer = LayerMask.NameToLayer("Monster");
        }
        LayerMask monsterMask = (monsterLayer != -1) ? (1 << monsterLayer) : ~0;

        // 2. 2D 배경 바닥 생성
        GameObject oldBg = GameObject.Find("CombatBackground_2D");
        if (oldBg != null) DestroyImmediate(oldBg);
        GameObject bgObj = new GameObject("CombatBackground_2D");
        SpriteRenderer bgSr = bgObj.AddComponent<SpriteRenderer>();
        bgSr.sprite = cachedSquareSprite;
        bgSr.color = new Color(0.24f, 0.27f, 0.30f);
        bgSr.sortingOrder = -10;
        bgObj.transform.localScale = new Vector3(36f, 22f, 1f);

        // 3. 애니메이션 폴더 및 플레이어 / 몬스터 순수 Rotation 컨트롤러 생성
        string animFolder = "Assets/GeneratedCombatAnims2D";
        if (!AssetDatabase.IsValidFolder(animFolder))
        {
            AssetDatabase.CreateFolder("Assets", "GeneratedCombatAnims2D");
        }
        AnimatorController playerController = Create2DPlayerAnimatorController(animFolder);
        AnimatorController monsterController = Create2DMonsterAnimatorController(animFolder);

        // 4. 2D 기본 도형 50개 플레이어 생성
        GameObject oldPlayer = GameObject.Find("Player_Knight_2D");
        if (oldPlayer != null) DestroyImmediate(oldPlayer);

        GameObject playerObj = new GameObject("Player_Knight_2D");
        playerObj.transform.position = new Vector3(-2.5f, 0f, 0f);

        Build50SpriteKnight(playerObj.transform);

        Animator playerAnim = playerObj.AddComponent<Animator>();
        playerAnim.runtimeAnimatorController = playerController;
        playerAnim.applyRootMotion = false;

        Rigidbody2D playerRb = playerObj.AddComponent<Rigidbody2D>();
        playerRb.gravityScale = 0f;
        playerRb.freezeRotation = true;

        CapsuleCollider2D playerCol = playerObj.AddComponent<CapsuleCollider2D>();
        playerCol.offset = new Vector2(0f, 0.9f);
        playerCol.size = new Vector2(0.7f, 1.8f);

        Component playerScript = playerObj.AddComponent(playerCtrlType);
        FieldInfo monsterLayerField = playerCtrlType.GetField("monsterLayer");
        if (monsterLayerField != null)
        {
            monsterLayerField.SetValue(playerScript, monsterMask);
        }

        // 5. 2D 기본 도형 30개 몬스터 생성 + 몬스터 애니메이터 연결
        GameObject oldMonster = GameObject.Find("Enemy_Monster_2D");
        if (oldMonster != null) DestroyImmediate(oldMonster);

        GameObject monsterObj = new GameObject("Enemy_Monster_2D");
        monsterObj.transform.position = new Vector3(2.5f, 0f, 0f);
        if (monsterLayer != -1) monsterObj.layer = monsterLayer;

        Build30SpriteMonster(monsterObj.transform);

        Animator monsterAnim = monsterObj.AddComponent<Animator>();
        monsterAnim.runtimeAnimatorController = monsterController;
        monsterAnim.applyRootMotion = false;

        Rigidbody2D monsterRb = monsterObj.AddComponent<Rigidbody2D>();
        monsterRb.gravityScale = 0f;
        monsterRb.freezeRotation = true;

        CapsuleCollider2D monsterCol = monsterObj.AddComponent<CapsuleCollider2D>();
        monsterCol.offset = new Vector2(0f, 0.95f);
        monsterCol.size = new Vector2(1.0f, 1.9f);

        monsterObj.AddComponent(monsterCtrlType);

        // 6. 메인 카메라 2D 세팅 + CameraFollow2D 자동 부착
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.transform.position = new Vector3(-2.5f, 1.0f, -10f);
            cam.transform.rotation = Quaternion.identity;
            cam.backgroundColor = new Color(0.16f, 0.18f, 0.22f);

            if (camFollowType != null)
            {
                Component existingFollow = cam.GetComponent(camFollowType);
                if (existingFollow == null) existingFollow = cam.gameObject.AddComponent(camFollowType);
                FieldInfo targetField = camFollowType.GetField("target");
                if (targetField != null) targetField.SetValue(existingFollow, playerObj.transform);
            }
        }

        Selection.activeGameObject = playerObj;
        Debug.Log("[완료] 2D 플레이어(50도형), 2D 몬스터(30도형 + 5종 애니메이션), 2D 카메라 팔로우 세팅 완료!");
    }

    private void OnGUI()
    {
        GUILayout.Space(12);
        GUILayout.Label("2D RPG 전투 테스트 씬 생성기", EditorStyles.boldLabel);
        GUILayout.Space(6);
        EditorGUILayout.HelpBox(
            "버튼을 누르면 아래 요소가 한 번에 구축됩니다:\n" +
            "- 2D 플레이어(50도형) + 순수 Z축 회전 6종 애니메이션\n" +
            "- 2D 몬스터(30도형) + 순수 Z축 회전 5종 애니메이션\n" +
            "- 2D 카메라 팔로우(CameraFollow2D) + 체력바/데미지 팝업",
            MessageType.Info
        );
        GUILayout.Space(10);

        if (GUILayout.Button("지금 바로 2D 전투 씬 구축하기", GUILayout.Height(40)))
        {
            BuildFull2DCombatScene();
        }
    }

    // =========================================================
    // 2D 기본 도형(SpriteRenderer) 50개 기사 조립
    // =========================================================
    private static void Build50SpriteKnight(Transform root)
    {
        GameObject visualRoot = new GameObject("VisualRoot");
        visualRoot.transform.SetParent(root);
        visualRoot.transform.localPosition = Vector3.zero;

        Color steel = new Color(0.75f, 0.78f, 0.84f);
        Color darkSteel = new Color(0.28f, 0.31f, 0.36f);
        Color gold = new Color(0.92f, 0.72f, 0.18f);
        Color blade = new Color(0.93f, 0.96f, 1.0f);
        Color visor = new Color(0.10f, 0.12f, 0.15f);

        int count = 0;

        Create2DPart("Torso_Core", false, new Vector2(0, 1.15f), new Vector2(0.55f, 0.65f), 0f, darkSteel, 2, visualRoot.transform, ref count);
        Create2DPart("Chestplate_Main", false, new Vector2(0.03f, 1.24f), new Vector2(0.50f, 0.44f), 0f, steel, 3, visualRoot.transform, ref count);
        Create2DPart("Chest_TrimTop", false, new Vector2(0.03f, 1.43f), new Vector2(0.52f, 0.06f), 0f, gold, 4, visualRoot.transform, ref count);
        Create2DPart("Chest_TrimMid", false, new Vector2(0.16f, 1.24f), new Vector2(0.06f, 0.40f), 0f, gold, 4, visualRoot.transform, ref count);
        Create2DPart("Abdomen_1", false, new Vector2(0.02f, 0.95f), new Vector2(0.46f, 0.11f), 0f, steel, 3, visualRoot.transform, ref count);
        Create2DPart("Abdomen_2", false, new Vector2(0.02f, 0.85f), new Vector2(0.44f, 0.11f), 0f, darkSteel, 3, visualRoot.transform, ref count);
        Create2DPart("Belt", false, new Vector2(0, 0.76f), new Vector2(0.58f, 0.09f), 0f, darkSteel, 4, visualRoot.transform, ref count);
        Create2DPart("Belt_Buckle", false, new Vector2(0.12f, 0.76f), new Vector2(0.14f, 0.11f), 0f, gold, 5, visualRoot.transform, ref count);

        Transform headRoot = new GameObject("Head_Root").transform;
        headRoot.SetParent(visualRoot.transform);
        headRoot.localPosition = new Vector3(0, 1.65f, 0);

        Create2DPart("Helmet_Dome", true, new Vector2(0, 0.06f), new Vector2(0.38f, 0.38f), 0f, steel, 4, headRoot, ref count);
        Create2DPart("Helmet_Face", false, new Vector2(0.04f, -0.02f), new Vector2(0.32f, 0.24f), 0f, steel, 4, headRoot, ref count);
        Create2DPart("Helmet_VisorSlit", false, new Vector2(0.11f, 0.02f), new Vector2(0.20f, 0.06f), 0f, visor, 5, headRoot, ref count);
        Create2DPart("Helmet_VisorBrow", false, new Vector2(0.10f, 0.07f), new Vector2(0.24f, 0.04f), -5f, gold, 6, headRoot, ref count);
        Create2DPart("Helmet_Crest", false, new Vector2(-0.02f, 0.25f), new Vector2(0.26f, 0.07f), 10f, gold, 3, headRoot, ref count);
        Create2DPart("Helmet_Plume", true, new Vector2(-0.16f, 0.22f), new Vector2(0.22f, 0.12f), -25f, gold, 2, headRoot, ref count);
        Create2DPart("Neck_Gorget", false, new Vector2(0, -0.15f), new Vector2(0.28f, 0.10f), 0f, darkSteel, 3, headRoot, ref count);

        Transform leftArm = new GameObject("LeftArm_Root").transform;
        leftArm.SetParent(visualRoot.transform);
        leftArm.localPosition = new Vector3(0.12f, 1.38f, 0);

        Create2DPart("L_Pauldron", true, new Vector2(0, 0.02f), new Vector2(0.26f, 0.24f), 0f, steel, 0, leftArm, ref count);
        Create2DPart("L_PauldronTrim", false, new Vector2(0, -0.06f), new Vector2(0.25f, 0.05f), 0f, gold, 1, leftArm, ref count);
        Create2DPart("L_UpperArm", false, new Vector2(0, -0.18f), new Vector2(0.14f, 0.22f), 0f, darkSteel, -1, leftArm, ref count);
        Create2DPart("L_Elbow", true, new Vector2(0, -0.31f), new Vector2(0.16f, 0.14f), 0f, steel, 0, leftArm, ref count);
        Create2DPart("L_Forearm", false, new Vector2(0, -0.45f), new Vector2(0.15f, 0.22f), 0f, steel, -1, leftArm, ref count);
        Create2DPart("L_Gauntlet", false, new Vector2(0, -0.60f), new Vector2(0.14f, 0.12f), 0f, darkSteel, 0, leftArm, ref count);
        Create2DPart("L_Knuckle", false, new Vector2(0.04f, -0.60f), new Vector2(0.06f, 0.08f), 0f, gold, 1, leftArm, ref count);

        Transform rightArm = new GameObject("RightArm_Root").transform;
        rightArm.SetParent(visualRoot.transform);
        rightArm.localPosition = new Vector3(-0.08f, 1.38f, 0);

        Create2DPart("R_Pauldron", true, new Vector2(0, 0.02f), new Vector2(0.28f, 0.26f), 0f, steel, 6, rightArm, ref count);
        Create2DPart("R_PauldronTrim", false, new Vector2(0, -0.07f), new Vector2(0.27f, 0.05f), 0f, gold, 7, rightArm, ref count);
        Create2DPart("R_UpperArm", false, new Vector2(0, -0.18f), new Vector2(0.15f, 0.22f), 0f, darkSteel, 5, rightArm, ref count);
        Create2DPart("R_Elbow", true, new Vector2(0, -0.31f), new Vector2(0.17f, 0.15f), 0f, steel, 6, rightArm, ref count);
        Create2DPart("R_Forearm", false, new Vector2(0, -0.45f), new Vector2(0.16f, 0.22f), 0f, steel, 5, rightArm, ref count);
        Create2DPart("R_Gauntlet", false, new Vector2(0, -0.60f), new Vector2(0.15f, 0.12f), 0f, darkSteel, 6, rightArm, ref count);
        Create2DPart("R_Knuckle", false, new Vector2(0.04f, -0.60f), new Vector2(0.06f, 0.08f), 0f, gold, 7, rightArm, ref count);

        Transform leftLeg = new GameObject("LeftLeg_Root").transform;
        leftLeg.SetParent(visualRoot.transform);
        leftLeg.localPosition = new Vector3(0.10f, 0.72f, 0);

        Create2DPart("L_Tasset", false, new Vector2(0.02f, -0.06f), new Vector2(0.22f, 0.16f), 0f, steel, 1, leftLeg, ref count);
        Create2DPart("L_Thigh", false, new Vector2(0, -0.20f), new Vector2(0.18f, 0.26f), 0f, darkSteel, 0, leftLeg, ref count);
        Create2DPart("L_Knee", true, new Vector2(0.03f, -0.36f), new Vector2(0.18f, 0.15f), 0f, steel, 1, leftLeg, ref count);
        Create2DPart("L_Greave", false, new Vector2(0, -0.52f), new Vector2(0.16f, 0.26f), 0f, steel, 0, leftLeg, ref count);
        Create2DPart("L_ShinTrim", false, new Vector2(0.05f, -0.52f), new Vector2(0.04f, 0.22f), 0f, gold, 1, leftLeg, ref count);
        Create2DPart("L_Foot", false, new Vector2(0.05f, -0.68f), new Vector2(0.26f, 0.09f), 0f, steel, 0, leftLeg, ref count);
        Create2DPart("L_Toe", true, new Vector2(0.16f, -0.68f), new Vector2(0.11f, 0.09f), 0f, darkSteel, 1, leftLeg, ref count);

        Transform rightLeg = new GameObject("RightLeg_Root").transform;
        rightLeg.SetParent(visualRoot.transform);
        rightLeg.localPosition = new Vector3(-0.08f, 0.72f, 0);

        Create2DPart("R_Tasset", false, new Vector2(0.02f, -0.06f), new Vector2(0.22f, 0.16f), 0f, steel, 3, rightLeg, ref count);
        Create2DPart("R_Thigh", false, new Vector2(0, -0.20f), new Vector2(0.18f, 0.26f), 0f, darkSteel, 2, rightLeg, ref count);
        Create2DPart("R_Knee", true, new Vector2(0.03f, -0.36f), new Vector2(0.18f, 0.15f), 0f, steel, 3, rightLeg, ref count);
        Create2DPart("R_Greave", false, new Vector2(0, -0.52f), new Vector2(0.16f, 0.26f), 0f, steel, 2, rightLeg, ref count);
        Create2DPart("R_ShinTrim", false, new Vector2(0.05f, -0.52f), new Vector2(0.04f, 0.22f), 0f, gold, 3, rightLeg, ref count);
        Create2DPart("R_Foot", false, new Vector2(0.05f, -0.68f), new Vector2(0.26f, 0.09f), 0f, steel, 2, rightLeg, ref count);
        Create2DPart("R_Toe", true, new Vector2(0.16f, -0.68f), new Vector2(0.11f, 0.09f), 0f, darkSteel, 3, rightLeg, ref count);

        Transform swordRoot = new GameObject("Sword_Root").transform;
        swordRoot.SetParent(rightArm);
        swordRoot.localPosition = new Vector3(0.06f, -0.60f, 0);
        swordRoot.localRotation = Quaternion.Euler(0f, 0f, -75f);

        Create2DPart("Sword_Pommel", true, new Vector2(0, -0.18f), new Vector2(0.09f, 0.09f), 0f, gold, 8, swordRoot, ref count);
        Create2DPart("Sword_Grip", false, new Vector2(0, -0.08f), new Vector2(0.05f, 0.16f), 0f, darkSteel, 7, swordRoot, ref count);
        Create2DPart("Sword_Crossguard", false, new Vector2(0, 0.02f), new Vector2(0.32f, 0.05f), 0f, gold, 8, swordRoot, ref count);
        Create2DPart("Sword_GuardGem", true, new Vector2(0, 0.02f), new Vector2(0.07f, 0.07f), 0f, steel, 9, swordRoot, ref count);
        Create2DPart("Sword_BladeMain", false, new Vector2(0, 0.48f), new Vector2(0.11f, 0.88f), 0f, blade, 7, swordRoot, ref count);
        Create2DPart("Sword_Fuller", false, new Vector2(0, 0.44f), new Vector2(0.03f, 0.74f), 0f, darkSteel, 8, swordRoot, ref count);
        Create2DPart("Sword_Tip", false, new Vector2(0, 0.94f), new Vector2(0.08f, 0.08f), 45f, blade, 7, swordRoot, ref count);
    }

    // =========================================================
    // 2D 기본 도형(SpriteRenderer) 30개 몬스터 조립 (VisualRoot 계층 포함)
    // =========================================================
    private static void Build30SpriteMonster(Transform root)
    {
        GameObject visualRoot = new GameObject("VisualRoot");
        visualRoot.transform.SetParent(root);
        visualRoot.transform.localPosition = Vector3.zero;

        Color skin = new Color(0.32f, 0.44f, 0.26f);
        Color armor = new Color(0.36f, 0.24f, 0.18f);
        Color horn = new Color(0.92f, 0.88f, 0.74f);
        Color eye = new Color(0.98f, 0.18f, 0.12f);

        int count = 0;

        Create2DPart("M_TorsoUpper", false, new Vector2(0, 1.35f), new Vector2(0.82f, 0.72f), -8f, skin, 2, visualRoot.transform, ref count);
        Create2DPart("M_TorsoLower", false, new Vector2(0, 0.86f), new Vector2(0.62f, 0.34f), 0f, armor, 3, visualRoot.transform, ref count);
        Create2DPart("M_ChestStrap", false, new Vector2(0, 1.35f), new Vector2(0.84f, 0.13f), 25f, armor, 4, visualRoot.transform, ref count);
        Create2DPart("M_BackSpike1", false, new Vector2(-0.42f, 1.58f), new Vector2(0.12f, 0.26f), 45f, horn, 1, visualRoot.transform, ref count);
        Create2DPart("M_BackSpike2", false, new Vector2(-0.44f, 1.32f), new Vector2(0.11f, 0.24f), 55f, horn, 1, visualRoot.transform, ref count);
        Create2DPart("M_BackSpike3", false, new Vector2(-0.40f, 1.06f), new Vector2(0.10f, 0.22f), 65f, horn, 1, visualRoot.transform, ref count);

        Transform headRoot = new GameObject("MonsterHead_Root").transform;
        headRoot.SetParent(visualRoot.transform);
        headRoot.localPosition = new Vector3(0.28f, 1.66f, 0);

        Create2DPart("M_HeadMain", false, new Vector2(0, 0.04f), new Vector2(0.42f, 0.36f), 0f, skin, 4, headRoot, ref count);
        Create2DPart("M_Jaw", false, new Vector2(0.04f, -0.14f), new Vector2(0.36f, 0.14f), 0f, skin, 4, headRoot, ref count);
        Create2DPart("M_Eye1", true, new Vector2(0.12f, 0.08f), new Vector2(0.08f, 0.06f), 0f, eye, 6, headRoot, ref count);
        Create2DPart("M_Eye2", true, new Vector2(0.02f, 0.08f), new Vector2(0.07f, 0.06f), 0f, eye, 5, headRoot, ref count);
        Create2DPart("M_HornFront", false, new Vector2(0.14f, 0.28f), new Vector2(0.09f, 0.28f), -25f, horn, 5, headRoot, ref count);
        Create2DPart("M_HornBack", false, new Vector2(-0.10f, 0.28f), new Vector2(0.09f, 0.26f), 20f, horn, 3, headRoot, ref count);
        Create2DPart("M_Tusk1", false, new Vector2(0.18f, -0.05f), new Vector2(0.05f, 0.14f), -15f, horn, 6, headRoot, ref count);
        Create2DPart("M_Tusk2", false, new Vector2(0.08f, -0.05f), new Vector2(0.05f, 0.12f), -10f, horn, 5, headRoot, ref count);

        Transform leftArm = new GameObject("MonsterLeftArm_Root").transform;
        leftArm.SetParent(visualRoot.transform);
        leftArm.localPosition = new Vector3(0.22f, 1.48f, 0);

        Create2DPart("M_LShoulder", true, new Vector2(0, 0), new Vector2(0.34f, 0.34f), 0f, armor, 0, leftArm, ref count);
        Create2DPart("M_LUpperArm", false, new Vector2(0.06f, -0.26f), new Vector2(0.22f, 0.32f), 12f, skin, -1, leftArm, ref count);
        Create2DPart("M_LForearm", false, new Vector2(0.14f, -0.56f), new Vector2(0.24f, 0.32f), 20f, skin, -1, leftArm, ref count);
        Create2DPart("M_LClaw1", false, new Vector2(0.22f, -0.78f), new Vector2(0.05f, 0.18f), 25f, horn, 0, leftArm, ref count);
        Create2DPart("M_LClaw2", false, new Vector2(0.14f, -0.78f), new Vector2(0.05f, 0.18f), 25f, horn, 0, leftArm, ref count);

        Transform rightArm = new GameObject("MonsterRightArm_Root").transform;
        rightArm.SetParent(visualRoot.transform);
        rightArm.localPosition = new Vector3(-0.18f, 1.48f, 0);

        Create2DPart("M_RShoulder", true, new Vector2(0, 0), new Vector2(0.36f, 0.36f), 0f, skin, 6, rightArm, ref count);
        Create2DPart("M_RUpperArm", false, new Vector2(0.04f, -0.26f), new Vector2(0.22f, 0.32f), 10f, skin, 5, rightArm, ref count);
        Create2DPart("M_RForearm", false, new Vector2(0.12f, -0.56f), new Vector2(0.24f, 0.32f), 18f, armor, 6, rightArm, ref count);
        Create2DPart("M_ClubHandle", false, new Vector2(0.38f, -0.68f), new Vector2(0.09f, 0.56f), -70f, armor, 7, rightArm, ref count);
        Create2DPart("M_ClubHead", true, new Vector2(0.74f, -0.56f), new Vector2(0.36f, 0.44f), -70f, horn, 8, rightArm, ref count);

        Transform leftLeg = new GameObject("MonsterLeftLeg_Root").transform;
        leftLeg.SetParent(visualRoot.transform);
        leftLeg.localPosition = new Vector3(0.16f, 0.68f, 0);

        Create2DPart("M_LThigh", false, new Vector2(0, -0.16f), new Vector2(0.26f, 0.30f), 0f, skin, 0, leftLeg, ref count);
        Create2DPart("M_LShin", false, new Vector2(0, -0.42f), new Vector2(0.22f, 0.28f), 0f, skin, 0, leftLeg, ref count);
        Create2DPart("M_LFoot", false, new Vector2(0.06f, -0.58f), new Vector2(0.34f, 0.14f), 0f, armor, 1, leftLeg, ref count);

        Transform rightLeg = new GameObject("MonsterRightLeg_Root").transform;
        rightLeg.SetParent(visualRoot.transform);
        rightLeg.localPosition = new Vector3(-0.16f, 0.68f, 0);

        Create2DPart("M_RThigh", false, new Vector2(0, -0.16f), new Vector2(0.26f, 0.30f), 0f, skin, 2, rightLeg, ref count);
        Create2DPart("M_RShin", false, new Vector2(0, -0.42f), new Vector2(0.22f, 0.28f), 0f, skin, 2, rightLeg, ref count);
        Create2DPart("M_RFoot", false, new Vector2(0.06f, -0.58f), new Vector2(0.34f, 0.14f), 0f, armor, 3, rightLeg, ref count);
    }

    private static void Create2DPart(string partName, bool isCircle, Vector2 localPos, Vector2 scale, float zAngle, Color color, int sortingOrder, Transform parent, ref int counter)
    {
        GameObject obj = new GameObject($"{counter + 1:00}_{partName}");
        obj.transform.SetParent(parent);
        obj.transform.localPosition = new Vector3(localPos.x, localPos.y, 0f);
        obj.transform.localRotation = Quaternion.Euler(0f, 0f, zAngle);
        obj.transform.localScale = new Vector3(scale.x, scale.y, 1f);

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = isCircle ? cachedCircleSprite : cachedSquareSprite;
        sr.color = color;
        sr.sortingOrder = sortingOrder;

        counter++;
    }

    // =========================================================
    // 플레이어 2D 애니메이터 컨트롤러 (6종 클립)
    // =========================================================
    private static AnimatorController Create2DPlayerAnimatorController(string folderPath)
    {
        string controllerPath = $"{folderPath}/Player2DCombatController.controller";
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

        controller.AddParameter("IsWalking", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsGuarding", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Death", AnimatorControllerParameterType.Trigger);

        AnimatorStateMachine rootStateMachine = controller.layers[0].stateMachine;

        AnimationClip idleClip = Build2DIdleClip(folderPath);
        AnimationClip walkClip = Build2DWalkClip(folderPath);
        AnimationClip attackClip = Build2DAttackClip(folderPath);
        AnimationClip guardClip = Build2DGuardClip(folderPath);
        AnimationClip hitClip = Build2DHitClip(folderPath);
        AnimationClip deathClip = Build2DDeathClip(folderPath);

        AnimatorState idleState = rootStateMachine.AddState("Idle");
        idleState.motion = idleClip;
        rootStateMachine.defaultState = idleState;

        AnimatorState walkState = rootStateMachine.AddState("Walk");
        walkState.motion = walkClip;

        AnimatorState guardState = rootStateMachine.AddState("Guard");
        guardState.motion = guardClip;

        AnimatorState attackState = rootStateMachine.AddState("Attack");
        attackState.motion = attackClip;

        AnimatorState hitState = rootStateMachine.AddState("Hit");
        hitState.motion = hitClip;

        AnimatorState deathState = rootStateMachine.AddState("Death");
        deathState.motion = deathClip;

        var toWalk = idleState.AddTransition(walkState);
        toWalk.AddCondition(AnimatorConditionMode.If, 0, "IsWalking");
        toWalk.hasExitTime = false;
        toWalk.duration = 0.08f;

        var toIdle = walkState.AddTransition(idleState);
        toIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsWalking");
        toIdle.hasExitTime = false;
        toIdle.duration = 0.08f;

        var idleToGuard = idleState.AddTransition(guardState);
        idleToGuard.AddCondition(AnimatorConditionMode.If, 0, "IsGuarding");
        idleToGuard.hasExitTime = false;
        idleToGuard.duration = 0.08f;

        var walkToGuard = walkState.AddTransition(guardState);
        walkToGuard.AddCondition(AnimatorConditionMode.If, 0, "IsGuarding");
        walkToGuard.hasExitTime = false;
        walkToGuard.duration = 0.08f;

        var guardToIdle = guardState.AddTransition(idleState);
        guardToIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsGuarding");
        guardToIdle.hasExitTime = false;
        guardToIdle.duration = 0.08f;

        var anyToAttack = rootStateMachine.AddAnyStateTransition(attackState);
        anyToAttack.AddCondition(AnimatorConditionMode.If, 0, "Attack");
        anyToAttack.hasExitTime = false;
        anyToAttack.duration = 0.05f;

        var attackToIdle = attackState.AddTransition(idleState);
        attackToIdle.hasExitTime = true;
        attackToIdle.exitTime = 0.9f;
        attackToIdle.duration = 0.08f;

        var anyToHit = rootStateMachine.AddAnyStateTransition(hitState);
        anyToHit.AddCondition(AnimatorConditionMode.If, 0, "Hit");
        anyToHit.hasExitTime = false;
        anyToHit.duration = 0.05f;

        var hitToIdle = hitState.AddTransition(idleState);
        hitToIdle.hasExitTime = true;
        hitToIdle.exitTime = 0.9f;
        hitToIdle.duration = 0.08f;

        var anyToDeath = rootStateMachine.AddAnyStateTransition(deathState);
        anyToDeath.AddCondition(AnimatorConditionMode.If, 0, "Death");
        anyToDeath.hasExitTime = false;
        anyToDeath.duration = 0.08f;

        AssetDatabase.SaveAssets();
        return controller;
    }

    // =========================================================
    // 몬스터 2D 애니메이터 컨트롤러 (5종 클립: Idle, Walk, Attack, Hit, Death)
    // =========================================================
    private static AnimatorController Create2DMonsterAnimatorController(string folderPath)
    {
        string controllerPath = $"{folderPath}/Monster2DCombatController.controller";
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

        controller.AddParameter("IsWalking", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Death", AnimatorControllerParameterType.Trigger);

        AnimatorStateMachine rootStateMachine = controller.layers[0].stateMachine;

        AnimationClip mIdle = BuildMonster2DIdleClip(folderPath);
        AnimationClip mWalk = BuildMonster2DWalkClip(folderPath);
        AnimationClip mAttack = BuildMonster2DAttackClip(folderPath);
        AnimationClip mHit = BuildMonster2DHitClip(folderPath);
        AnimationClip mDeath = BuildMonster2DDeathClip(folderPath);

        AnimatorState idleState = rootStateMachine.AddState("Monster_Idle");
        idleState.motion = mIdle;
        rootStateMachine.defaultState = idleState;

        AnimatorState walkState = rootStateMachine.AddState("Monster_Walk");
        walkState.motion = mWalk;

        AnimatorState attackState = rootStateMachine.AddState("Monster_Attack");
        attackState.motion = mAttack;

        AnimatorState hitState = rootStateMachine.AddState("Monster_Hit");
        hitState.motion = mHit;

        AnimatorState deathState = rootStateMachine.AddState("Monster_Death");
        deathState.motion = mDeath;

        var toWalk = idleState.AddTransition(walkState);
        toWalk.AddCondition(AnimatorConditionMode.If, 0, "IsWalking");
        toWalk.hasExitTime = false;
        toWalk.duration = 0.08f;

        var toIdle = walkState.AddTransition(idleState);
        toIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsWalking");
        toIdle.hasExitTime = false;
        toIdle.duration = 0.08f;

        var anyToAttack = rootStateMachine.AddAnyStateTransition(attackState);
        anyToAttack.AddCondition(AnimatorConditionMode.If, 0, "Attack");
        anyToAttack.hasExitTime = false;
        anyToAttack.duration = 0.05f;

        var attackToIdle = attackState.AddTransition(idleState);
        attackToIdle.hasExitTime = true;
        attackToIdle.exitTime = 0.9f;
        attackToIdle.duration = 0.08f;

        var anyToHit = rootStateMachine.AddAnyStateTransition(hitState);
        anyToHit.AddCondition(AnimatorConditionMode.If, 0, "Hit");
        anyToHit.hasExitTime = false;
        anyToHit.duration = 0.05f;

        var hitToIdle = hitState.AddTransition(idleState);
        hitToIdle.hasExitTime = true;
        hitToIdle.exitTime = 0.9f;
        hitToIdle.duration = 0.08f;

        var anyToDeath = rootStateMachine.AddAnyStateTransition(deathState);
        anyToDeath.AddCondition(AnimatorConditionMode.If, 0, "Death");
        anyToDeath.hasExitTime = false;
        anyToDeath.duration = 0.08f;

        AssetDatabase.SaveAssets();
        return controller;
    }

    // --- 플레이어 2D 클립 ---
    private static AnimationClip Build2DIdleClip(string folder)
    {
        AnimationClip clip = CreateBaseClip("Idle", true);
        float[] t = { 0f, 0.6f, 1.2f };
        SetZRotationCurve(clip, "VisualRoot", t, new float[] { 0f, -2.5f, 0f });
        SetZRotationCurve(clip, "VisualRoot/RightArm_Root", t, new float[] { 8f, 14f, 8f });
        SetZRotationCurve(clip, "VisualRoot/LeftArm_Root", t, new float[] { -6f, -12f, -6f });
        AssetDatabase.CreateAsset(clip, $"{folder}/Idle.anim");
        return clip;
    }

    private static AnimationClip Build2DWalkClip(string folder)
    {
        AnimationClip clip = CreateBaseClip("Walk", true);
        float[] t = { 0f, 0.18f, 0.36f, 0.54f, 0.72f };
        SetZRotationCurve(clip, "VisualRoot", t, new float[] { -4f, -7f, -4f, -7f, -4f });
        SetZRotationCurve(clip, "VisualRoot/LeftLeg_Root", t, new float[] { 0f, 32f, 0f, -32f, 0f });
        SetZRotationCurve(clip, "VisualRoot/RightLeg_Root", t, new float[] { 0f, -32f, 0f, 32f, 0f });
        SetZRotationCurve(clip, "VisualRoot/LeftArm_Root", t, new float[] { 0f, -28f, 0f, 28f, 0f });
        SetZRotationCurve(clip, "VisualRoot/RightArm_Root", t, new float[] { 10f, 30f, 10f, -15f, 10f });
        AssetDatabase.CreateAsset(clip, $"{folder}/Walk.anim");
        return clip;
    }

    private static AnimationClip Build2DAttackClip(string folder)
    {
        AnimationClip clip = CreateBaseClip("Attack", false);
        float[] t = { 0f, 0.12f, 0.25f, 0.42f };
        SetZRotationCurve(clip, "VisualRoot", t, new float[] { 0f, 12f, -16f, 0f });
        SetZRotationCurve(clip, "VisualRoot/RightArm_Root", t, new float[] { 10f, 140f, -45f, 8f });
        SetZRotationCurve(clip, "VisualRoot/LeftArm_Root", t, new float[] { -5f, 35f, -30f, -5f });
        AssetDatabase.CreateAsset(clip, $"{folder}/Attack.anim");
        return clip;
    }

    private static AnimationClip Build2DGuardClip(string folder)
    {
        AnimationClip clip = CreateBaseClip("Guard", true);
        float[] t = { 0f, 0.4f, 0.8f };
        SetZRotationCurve(clip, "VisualRoot", t, new float[] { -6f, -8f, -6f });
        SetZRotationCurve(clip, "VisualRoot/RightArm_Root", t, new float[] { 85f, 88f, 85f });
        SetZRotationCurve(clip, "VisualRoot/LeftArm_Root", t, new float[] { 70f, 73f, 70f });
        AssetDatabase.CreateAsset(clip, $"{folder}/Guard.anim");
        return clip;
    }

    private static AnimationClip Build2DHitClip(string folder)
    {
        AnimationClip clip = CreateBaseClip("Hit", false);
        float[] t = { 0f, 0.12f, 0.35f };
        SetZRotationCurve(clip, "VisualRoot", t, new float[] { 0f, 22f, 0f });
        SetZRotationCurve(clip, "VisualRoot/Head_Root", t, new float[] { 0f, 28f, 0f });
        SetZRotationCurve(clip, "VisualRoot/RightArm_Root", t, new float[] { 8f, -25f, 8f });
        AssetDatabase.CreateAsset(clip, $"{folder}/Hit.anim");
        return clip;
    }

    private static AnimationClip Build2DDeathClip(string folder)
    {
        AnimationClip clip = CreateBaseClip("Death", false);
        float[] t = { 0f, 0.35f, 0.7f };
        SetZRotationCurve(clip, "VisualRoot", t, new float[] { 0f, 45f, 88f });
        SetZRotationCurve(clip, "VisualRoot/RightArm_Root", t, new float[] { 8f, -25f, -45f });
        SetZRotationCurve(clip, "VisualRoot/LeftArm_Root", t, new float[] { -6f, 25f, 45f });
        AssetDatabase.CreateAsset(clip, $"{folder}/Death.anim");
        return clip;
    }

    // --- 몬스터 2D 클립 (순수 Z축 Rotation, Position 키프레임 없음) ---
    private static AnimationClip BuildMonster2DIdleClip(string folder)
    {
        AnimationClip clip = CreateBaseClip("Monster_Idle", true);
        float[] t = { 0f, 0.55f, 1.1f };
        SetZRotationCurve(clip, "VisualRoot", t, new float[] { 0f, -4f, 0f });
        SetZRotationCurve(clip, "VisualRoot/MonsterHead_Root", t, new float[] { 0f, 6f, 0f });
        SetZRotationCurve(clip, "VisualRoot/MonsterRightArm_Root", t, new float[] { 0f, 10f, 0f });
        SetZRotationCurve(clip, "VisualRoot/MonsterLeftArm_Root", t, new float[] { 0f, -8f, 0f });
        AssetDatabase.CreateAsset(clip, $"{folder}/Monster_Idle.anim");
        return clip;
    }

    private static AnimationClip BuildMonster2DWalkClip(string folder)
    {
        AnimationClip clip = CreateBaseClip("Monster_Walk", true);
        float[] t = { 0f, 0.2f, 0.4f, 0.6f, 0.8f };
        SetZRotationCurve(clip, "VisualRoot", t, new float[] { -5f, -9f, -5f, -9f, -5f });
        SetZRotationCurve(clip, "VisualRoot/MonsterLeftLeg_Root", t, new float[] { 0f, 28f, 0f, -28f, 0f });
        SetZRotationCurve(clip, "VisualRoot/MonsterRightLeg_Root", t, new float[] { 0f, -28f, 0f, 28f, 0f });
        SetZRotationCurve(clip, "VisualRoot/MonsterLeftArm_Root", t, new float[] { 0f, -24f, 0f, 24f, 0f });
        SetZRotationCurve(clip, "VisualRoot/MonsterRightArm_Root", t, new float[] { 5f, 22f, 5f, -15f, 5f });
        AssetDatabase.CreateAsset(clip, $"{folder}/Monster_Walk.anim");
        return clip;
    }

    private static AnimationClip BuildMonster2DAttackClip(string folder)
    {
        AnimationClip clip = CreateBaseClip("Monster_Attack", false);
        float[] t = { 0f, 0.16f, 0.32f, 0.52f };
        SetZRotationCurve(clip, "VisualRoot", t, new float[] { 0f, 15f, -20f, 0f });
        SetZRotationCurve(clip, "VisualRoot/MonsterRightArm_Root", t, new float[] { 0f, 130f, -55f, 0f });
        SetZRotationCurve(clip, "VisualRoot/MonsterLeftArm_Root", t, new float[] { 0f, 40f, -35f, 0f });
        SetZRotationCurve(clip, "VisualRoot/MonsterHead_Root", t, new float[] { 0f, 12f, -15f, 0f });
        AssetDatabase.CreateAsset(clip, $"{folder}/Monster_Attack.anim");
        return clip;
    }

    private static AnimationClip BuildMonster2DHitClip(string folder)
    {
        AnimationClip clip = CreateBaseClip("Monster_Hit", false);
        float[] t = { 0f, 0.12f, 0.35f };
        SetZRotationCurve(clip, "VisualRoot", t, new float[] { 0f, 24f, 0f });
        SetZRotationCurve(clip, "VisualRoot/MonsterHead_Root", t, new float[] { 0f, 30f, 0f });
        SetZRotationCurve(clip, "VisualRoot/MonsterRightArm_Root", t, new float[] { 0f, -28f, 0f });
        AssetDatabase.CreateAsset(clip, $"{folder}/Monster_Hit.anim");
        return clip;
    }

    private static AnimationClip BuildMonster2DDeathClip(string folder)
    {
        AnimationClip clip = CreateBaseClip("Monster_Death", false);
        float[] t = { 0f, 0.35f, 0.75f };
        SetZRotationCurve(clip, "VisualRoot", t, new float[] { 0f, 48f, 90f });
        SetZRotationCurve(clip, "VisualRoot/MonsterRightArm_Root", t, new float[] { 0f, -30f, -55f });
        SetZRotationCurve(clip, "VisualRoot/MonsterLeftArm_Root", t, new float[] { 0f, 25f, 45f });
        AssetDatabase.CreateAsset(clip, $"{folder}/Monster_Death.anim");
        return clip;
    }

    private static AnimationClip CreateBaseClip(string clipName, bool loop)
    {
        AnimationClip clip = new AnimationClip();
        clip.name = clipName;
        if (loop)
        {
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
        }
        return clip;
    }

    private static void SetZRotationCurve(AnimationClip clip, string relativePath, float[] times, float[] zAngles)
    {
        AnimationCurve curveZ = new AnimationCurve();
        for (int i = 0; i < times.Length; i++)
        {
            curveZ.AddKey(times[i], zAngles[i]);
        }
        clip.SetCurve(relativePath, typeof(Transform), "localEulerAnglesRaw.z", curveZ);
    }

    private static void EnsureSprites()
    {
        if (cachedSquareSprite == null)
        {
            Texture2D sqTex = new Texture2D(32, 32);
            Color[] colors = new Color[32 * 32];
            for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
            sqTex.SetPixels(colors);
            sqTex.Apply();
            cachedSquareSprite = Sprite.Create(sqTex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
        }

        if (cachedCircleSprite == null)
        {
            int size = 64;
            Texture2D cirTex = new Texture2D(size, size);
            float r = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - r + 0.5f;
                    float dy = y - r + 0.5f;
                    cirTex.SetPixel(x, y, (dx * dx + dy * dy <= r * r) ? Color.white : Color.clear);
                }
            }
            cirTex.Apply();
            cachedCircleSprite = Sprite.Create(cirTex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }

    private static Type FindTypeByName(string className)
    {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type t = assembly.GetType(className);
            if (t != null) return t;
            foreach (Type type in assembly.GetTypes())
            {
                if (type.Name == className) return type;
            }
        }
        return null;
    }

    private static void CreateLayer(string layerName)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layersProp = tagManager.FindProperty("layers");
        for (int i = 8; i < layersProp.arraySize; i++)
        {
            SerializedProperty sp = layersProp.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(sp.stringValue))
            {
                sp.stringValue = layerName;
                tagManager.ApplyModifiedProperties();
                return;
            }
        }
    }
}
#endif
