using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class Survival30sAllInOneEditor : EditorWindow
{
    private const string ScriptsFolder = "Assets/Scripts";
    private const string PrefabsFolder = "Assets/Prefabs";
    private const string SpritesFolder = "Assets/GeneratedSprites";

    private float survivalGoalTime = 30f;
    private float monsterSpawnInterval = 5f;
    private float itemSpawnInterval = 6f;
    private Vector2 arenaSize = new Vector2(22f, 22f);

    [MenuItem("Tools/30s Survival Game Builder")]
    public static void ShowWindow()
    {
        GetWindow<Survival30sAllInOneEditor>("30s Survival Builder");
    }

    private void OnGUI()
    {
        GUILayout.Label("30초 생존 게임 원클릭 빌드 & 씬 배치", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "1단계: 아래 '1. 스크립트 자동 생성'을 누르면 필요한 모든 런타임 스크립트가 Assets/Scripts에 생성됩니다.\n" +
            "2단계: 컴파일 완료 후 '2. 씬에 전체 게임 배치'를 누르면 플레이어, 카메라, 몬스터스포너(4종), 속도 아이템, 30초 목표, 외곽 벽이 씬에 자동 배치됩니다.",
            MessageType.Info);

        EditorGUILayout.Space(8);
        survivalGoalTime = EditorGUILayout.FloatField("생존 목표 시간 (초)", survivalGoalTime);
        monsterSpawnInterval = EditorGUILayout.FloatField("몬스터 소환 주기 (초)", monsterSpawnInterval);
        itemSpawnInterval = EditorGUILayout.FloatField("속도 아이템 주기 (초)", itemSpawnInterval);
        arenaSize = EditorGUILayout.Vector2Field("맵 크기 (가로, 세로)", arenaSize);

        EditorGUILayout.Space(12);
        if (GUILayout.Button("1. 필수 런타임 스크립트 일괄 생성 (Assets/Scripts)", GUILayout.Height(35)))
        {
            GenerateAllRuntimeScripts();
        }

        EditorGUILayout.Space(6);
        if (GUILayout.Button("2. 씬에 전체 게임 오브젝트 자동 배치 및 연결", GUILayout.Height(40)))
        {
            BuildCompleteScene();
        }
    }

    private void GenerateAllRuntimeScripts()
    {
        if (!AssetDatabase.IsValidFolder(ScriptsFolder))
        {
            AssetDatabase.CreateFolder("Assets", "Scripts");
        }

        File.WriteAllText($"{ScriptsFolder}/PlayerController2D.cs", GetPlayerControllerCode());
        File.WriteAllText($"{ScriptsFolder}/PlayerHealthAndBuff2D.cs", GetPlayerStatusCode());
        File.WriteAllText($"{ScriptsFolder}/MonsterChase2D.cs", GetMonsterChaseCode());
        File.WriteAllText($"{ScriptsFolder}/MonsterSpawner2D.cs", GetMonsterSpawnerCode());
        File.WriteAllText($"{ScriptsFolder}/SpeedBoostItem2D.cs", GetSpeedItemCode());
        File.WriteAllText($"{ScriptsFolder}/ItemSpawner2D.cs", GetItemSpawnerCode());
        File.WriteAllText($"{ScriptsFolder}/CameraFollow2D.cs", GetCameraFollowCode());
        File.WriteAllText($"{ScriptsFolder}/GameManager.cs", GetGameManagerCode());

        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("스크립트 생성 완료",
            "Assets/Scripts 폴더에 8개의 런타임 스크립트가 생성되었습니다.\n잠시 컴파일이 끝난 뒤 '2. 씬에 전체 게임 오브젝트 자동 배치' 버튼을 눌러주세요.",
            "확인");
    }

    private void BuildCompleteScene()
    {
        System.Type gmType = FindRuntimeType("GameManager");
        System.Type pcType = FindRuntimeType("PlayerController2D");
        System.Type pbType = FindRuntimeType("PlayerHealthAndBuff2D");
        System.Type mcType = FindRuntimeType("MonsterChase2D");
        System.Type msType = FindRuntimeType("MonsterSpawner2D");
        System.Type siType = FindRuntimeType("SpeedBoostItem2D");
        System.Type isType = FindRuntimeType("ItemSpawner2D");
        System.Type cfType = FindRuntimeType("CameraFollow2D");

        if (gmType == null || pcType == null || pbType == null || mcType == null ||
            msType == null || siType == null || isType == null || cfType == null)
        {
            EditorUtility.DisplayDialog("컴파일 필요",
                "런타임 스크립트가 아직 없거나 컴파일 중입니다.\n먼저 '1. 필수 런타임 스크립트 일괄 생성'을 누르고 우측 하단 로딩이 끝난 뒤 실행해 주세요.",
                "확인");
            return;
        }

        if (!AssetDatabase.IsValidFolder(PrefabsFolder)) AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder(SpritesFolder)) AssetDatabase.CreateFolder("Assets", "GeneratedSprites");

        Sprite squareSprite = CreateSprite("SquareSprite.png", 64, 64, false);
        Sprite circleSprite = CreateSprite("CircleSprite.png", 64, 64, true);
        InputActionAsset inputAsset = FindOrCreateInputActions();

        string[] cleanupNames = { "GameManager", "Player", "MonsterSpawner", "ItemSpawner", "ArenaBoundaries" };
        foreach (string objName in cleanupNames)
        {
            GameObject old = GameObject.Find(objName);
            if (old != null) Undo.DestroyObjectImmediate(old);
        }

        Vector2 halfArea = new Vector2(arenaSize.x * 0.5f - 1.5f, arenaSize.y * 0.5f - 1.5f);

        CreateArenaBoundaries(arenaSize, squareSprite);

        GameObject gmObj = new GameObject("GameManager");
        Component gmComp = gmObj.AddComponent(gmType);
        SerializedObject soGm = new SerializedObject(gmComp);
        SetFloat(soGm, "targetSurvivalTime", survivalGoalTime);
        soGm.ApplyModifiedProperties();
        Undo.RegisterCreatedObjectUndo(gmObj, "Create GameManager");

        GameObject playerObj = new GameObject("Player");
        playerObj.tag = "Player";
        SpriteRenderer pSr = playerObj.AddComponent<SpriteRenderer>();
        pSr.sprite = squareSprite;
        pSr.color = new Color(0.2f, 0.75f, 1f);

        Rigidbody2D pRb = playerObj.AddComponent<Rigidbody2D>();
        pRb.gravityScale = 0f;
        pRb.freezeRotation = true;
        playerObj.AddComponent<BoxCollider2D>();

        Component pcComp = playerObj.AddComponent(pcType);
        playerObj.AddComponent(pbType);

        SerializedObject soPc = new SerializedObject(pcComp);
        SerializedProperty iaProp = soPc.FindProperty("inputActions");
        if (iaProp != null) iaProp.objectReferenceValue = inputAsset;
        soPc.ApplyModifiedProperties();
        Undo.RegisterCreatedObjectUndo(playerObj, "Create Player");

        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 7.5f;
        }
        cam.backgroundColor = new Color(0.12f, 0.14f, 0.18f);
        Component cfComp = cam.GetComponent(cfType) ?? cam.gameObject.AddComponent(cfType);
        SerializedObject soCf = new SerializedObject(cfComp);
        SerializedProperty targetProp = soCf.FindProperty("target");
        if (targetProp != null) targetProp.objectReferenceValue = playerObj.transform;
        soCf.ApplyModifiedProperties();

        List<GameObject> monsterPrefabs = EnsureFourMonsterPrefabs(squareSprite, mcType);
        GameObject mSpawnerObj = new GameObject("MonsterSpawner");
        Component msComp = mSpawnerObj.AddComponent(msType);
        SerializedObject soMs = new SerializedObject(msComp);
        SerializedProperty listProp = soMs.FindProperty("monsterPrefabs");
        if (listProp != null)
        {
            listProp.ClearArray();
            for (int i = 0; i < monsterPrefabs.Count; i++)
            {
                listProp.InsertArrayElementAtIndex(i);
                listProp.GetArrayElementAtIndex(i).objectReferenceValue = monsterPrefabs[i];
            }
        }
        SetFloat(soMs, "spawnInterval", monsterSpawnInterval);
        SetVector2(soMs, "spawnAreaMin", -halfArea);
        SetVector2(soMs, "spawnAreaMax", halfArea);
        soMs.ApplyModifiedProperties();
        Undo.RegisterCreatedObjectUndo(mSpawnerObj, "Create MonsterSpawner");

        GameObject itemPrefab = EnsureSpeedItemPrefab(circleSprite, siType);
        GameObject iSpawnerObj = new GameObject("ItemSpawner");
        Component isComp = iSpawnerObj.AddComponent(isType);
        SerializedObject soIs = new SerializedObject(isComp);
        SerializedProperty ipProp = soIs.FindProperty("speedItemPrefab");
        if (ipProp != null) ipProp.objectReferenceValue = itemPrefab;
        SetFloat(soIs, "spawnInterval", itemSpawnInterval);
        SetVector2(soIs, "spawnAreaMin", -halfArea);
        SetVector2(soIs, "spawnAreaMax", halfArea);
        soIs.ApplyModifiedProperties();
        Undo.RegisterCreatedObjectUndo(iSpawnerObj, "Create ItemSpawner");

        Selection.activeGameObject = playerObj;
        EditorUtility.DisplayDialog("씬 배치 완료",
            "모든 게임 요소가 씬에 배치되었습니다!\n상단 Play(▶) 버튼을 눌러 WASD로 테스트하세요.",
            "확인");
    }

    private void CreateArenaBoundaries(Vector2 size, Sprite sprite)
    {
        GameObject parent = new GameObject("ArenaBoundaries");
        Undo.RegisterCreatedObjectUndo(parent, "Create ArenaBoundaries");

        float halfW = size.x * 0.5f;
        float halfH = size.y * 0.5f;
        float thickness = 1f;

        CreateWall(parent.transform, "Wall_Top", new Vector2(0, halfH + thickness * 0.5f), new Vector2(size.x + thickness * 2f, thickness), sprite);
        CreateWall(parent.transform, "Wall_Bottom", new Vector2(0, -halfH - thickness * 0.5f), new Vector2(size.x + thickness * 2f, thickness), sprite);
        CreateWall(parent.transform, "Wall_Left", new Vector2(-halfW - thickness * 0.5f, 0), new Vector2(thickness, size.y), sprite);
        CreateWall(parent.transform, "Wall_Right", new Vector2(halfW + thickness * 0.5f, 0), new Vector2(thickness, size.y), sprite);
    }

    private void CreateWall(Transform parent, string name, Vector2 pos, Vector2 scale, Sprite sprite)
    {
        GameObject wall = new GameObject(name);
        wall.transform.SetParent(parent);
        wall.transform.position = pos;
        wall.transform.localScale = new Vector3(scale.x, scale.y, 1f);

        SpriteRenderer sr = wall.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = new Color(0.35f, 0.38f, 0.45f);
        wall.AddComponent<BoxCollider2D>();
    }

    private List<GameObject> EnsureFourMonsterPrefabs(Sprite sprite, System.Type chaseType)
    {
        List<GameObject> prefabs = new List<GameObject>();
        string[] guids = AssetDatabase.FindAssets("Monster t:Prefab", new[] { PrefabsFolder });

        foreach (string guid in guids)
        {
            if (prefabs.Count >= 4) break;
            GameObject pf = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
            if (pf != null) prefabs.Add(pf);
        }

        Color[] colors = { Color.red, new Color(1f, 0.5f, 0f), Color.magenta, new Color(0.65f, 0.1f, 0.1f) };
        float[] speeds = { 3.0f, 3.8f, 4.5f, 2.6f };

        for (int i = prefabs.Count; i < 4; i++)
        {
            string path = $"{PrefabsFolder}/Monster_Type{i + 1}.prefab";
            GameObject temp = new GameObject($"Monster_Type{i + 1}");
            SpriteRenderer sr = temp.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = colors[i];

            Rigidbody2D rb = temp.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            temp.AddComponent<BoxCollider2D>();

            Component chaseComp = temp.AddComponent(chaseType);
            SerializedObject so = new SerializedObject(chaseComp);
            SetFloat(so, "chaseSpeed", speeds[i]);
            so.ApplyModifiedProperties();

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(temp, path);
            DestroyImmediate(temp);
            prefabs.Add(saved);
        }
        return prefabs;
    }

    private GameObject EnsureSpeedItemPrefab(Sprite sprite, System.Type itemType)
    {
        string path = $"{PrefabsFolder}/SpeedBoostItem.prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) return existing;

        GameObject temp = new GameObject("SpeedBoostItem");
        SpriteRenderer sr = temp.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = Color.yellow;
        temp.transform.localScale = Vector3.one * 0.65f;

        CircleCollider2D col = temp.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        temp.AddComponent(itemType);

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(temp, path);
        DestroyImmediate(temp);
        return saved;
    }

    private Sprite CreateSprite(string fileName, int w, int h, bool circle)
    {
        string path = $"{SpritesFolder}/{fileName}";
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing != null) return existing;

        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Vector2 center = new Vector2(w * 0.5f, h * 0.5f);
        float radius = w * 0.48f;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                tex.SetPixel(x, y, (!circle || Vector2.Distance(new Vector2(x, y), center) <= radius) ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(path);

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 64f;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private InputActionAsset FindOrCreateInputActions()
    {
        string[] guids = AssetDatabase.FindAssets("t:InputActionAsset");
        if (guids.Length > 0)
            return AssetDatabase.LoadAssetAtPath<InputActionAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));

        InputActionAsset asset = ScriptableObject.CreateInstance<InputActionAsset>();
        InputActionMap map = new InputActionMap("Player");
        InputAction move = map.AddAction("Move", InputActionType.Value);
        move.expectedControlType = "Vector2";
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        asset.AddActionMap(map);

        string path = "Assets/PlayerInputActions.inputactions";
        File.WriteAllText(path, asset.ToJson());
        AssetDatabase.ImportAsset(path);
        return AssetDatabase.LoadAssetAtPath<InputActionAsset>(path);
    }

    private System.Type FindRuntimeType(string typeName)
    {
        foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
        {
            System.Type t = asm.GetType(typeName);
            if (t != null) return t;
        }
        return null;
    }

    private void SetFloat(SerializedObject obj, string prop, float val)
    {
        SerializedProperty p = obj.FindProperty(prop);
        if (p != null) p.floatValue = val;
    }

    private void SetVector2(SerializedObject obj, string prop, Vector2 val)
    {
        SerializedProperty p = obj.FindProperty(prop);
        if (p != null) p.vector2Value = val;
    }

    private string GetPlayerControllerCode() => @"using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private InputActionAsset inputActions;

    private Rigidbody2D rb;
    private InputAction moveAction;
    private Vector2 moveInput;
    private float speedMultiplier = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        if (inputActions != null)
        {
            var map = inputActions.FindActionMap(""Player"", true);
            moveAction = map.FindAction(""Move"", true);
        }
        else
        {
            moveAction = new InputAction(""Move"", InputActionType.Value);
            moveAction.expectedControlType = ""Vector2"";
            moveAction.AddCompositeBinding(""2DVector"")
                .With(""Up"", ""<Keyboard>/w"")
                .With(""Down"", ""<Keyboard>/s"")
                .With(""Left"", ""<Keyboard>/a"")
                .With(""Right"", ""<Keyboard>/d"");
        }
    }

    private void OnEnable() => moveAction?.Enable();
    private void OnDisable() => moveAction?.Disable();

    private void Update()
    {
        if (moveAction != null) moveInput = moveAction.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * (moveSpeed * speedMultiplier);
    }

    public void SetSpeedMultiplier(float multiplier) => speedMultiplier = Mathf.Max(0.1f, multiplier);
}";

    private string GetPlayerStatusCode() => @"using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerController2D))]
public class PlayerHealthAndBuff2D : MonoBehaviour
{
    private PlayerController2D controller;
    private Coroutine buffRoutine;

    private void Awake() => controller = GetComponent<PlayerController2D>();

    public void ApplySpeedBoost(float multiplier, float duration)
    {
        if (buffRoutine != null) StopCoroutine(buffRoutine);
        buffRoutine = StartCoroutine(BoostRoutine(multiplier, duration));
    }

    private IEnumerator BoostRoutine(float multiplier, float duration)
    {
        controller.SetSpeedMultiplier(multiplier);
        yield return new WaitForSeconds(duration);
        controller.SetSpeedMultiplier(1f);
        buffRoutine = null;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(""Enemy"") || collision.gameObject.GetComponent<MonsterChase2D>() != null)
        {
            if (GameManager.Instance != null) GameManager.Instance.TriggerGameOver();
        }
    }
}";

    private string GetMonsterChaseCode() => @"using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MonsterChase2D : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float detectionRange = 25f;
    [SerializeField] private float stopDistance = 0.2f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag(""Player"");
            if (player != null) target = player.transform;
        }
    }

    private void FixedUpdate()
    {
        if (target == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 dir = (Vector2)target.position - rb.position;
        float dist = dir.magnitude;
        rb.linearVelocity = (dist <= detectionRange && dist > stopDistance) ? dir.normalized * chaseSpeed : Vector2.zero;
    }
}";

    private string GetMonsterSpawnerCode() => @"using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterSpawner2D : MonoBehaviour
{
    [SerializeField] private List<GameObject> monsterPrefabs = new List<GameObject>();
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private int maxMonsterCount = 20;
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-9f, -9f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(9f, 9f);
    [SerializeField] private float minDistanceFromPlayer = 3.5f;
    [SerializeField] private float checkRadius = 0.6f;
    [SerializeField] private LayerMask obstacleLayer = ~0;

    private Transform playerTransform;
    private readonly List<GameObject> spawned = new List<GameObject>();

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag(""Player"");
        if (p != null) playerTransform = p.transform;
        SpawnMonster();
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(spawnInterval);
        while (true)
        {
            yield return wait;
            spawned.RemoveAll(m => m == null);
            if (spawned.Count < maxMonsterCount) SpawnMonster();
        }
    }

    private void SpawnMonster()
    {
        if (monsterPrefabs == null || monsterPrefabs.Count == 0) return;

        for (int i = 0; i < 30; i++)
        {
            Vector2 pos = new Vector2(Random.Range(spawnAreaMin.x, spawnAreaMax.x), Random.Range(spawnAreaMin.y, spawnAreaMax.y));
            if (playerTransform != null && Vector2.Distance(pos, playerTransform.position) < minDistanceFromPlayer) continue;

            if (Physics2D.OverlapCircle(pos, checkRadius, obstacleLayer) == null)
            {
                GameObject prefab = monsterPrefabs[Random.Range(0, monsterPrefabs.Count)];
                if (prefab != null) spawned.Add(Instantiate(prefab, pos, Quaternion.identity));
                return;
            }
        }
    }
}";

    private string GetSpeedItemCode() => @"using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SpeedBoostItem2D : MonoBehaviour
{
    [SerializeField] private float speedMultiplier = 1.7f;
    [SerializeField] private float boostDuration = 4f;

    private void Awake() => GetComponent<Collider2D>().isTrigger = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(""Player""))
        {
            var buff = other.GetComponent<PlayerHealthAndBuff2D>();
            if (buff != null) buff.ApplySpeedBoost(speedMultiplier, boostDuration);
            Destroy(gameObject);
        }
    }
}";

    private string GetItemSpawnerCode() => @"using System.Collections;
using UnityEngine;

public class ItemSpawner2D : MonoBehaviour
{
    [SerializeField] private GameObject speedItemPrefab;
    [SerializeField] private float spawnInterval = 6f;
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-9f, -9f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(9f, 9f);
    [SerializeField] private float checkRadius = 0.5f;
    [SerializeField] private LayerMask obstacleLayer = ~0;

    private void Start()
    {
        SpawnItem();
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(spawnInterval);
        while (true)
        {
            yield return wait;
            SpawnItem();
        }
    }

    private void SpawnItem()
    {
        if (speedItemPrefab == null) return;
        for (int i = 0; i < 25; i++)
        {
            Vector2 pos = new Vector2(Random.Range(spawnAreaMin.x, spawnAreaMax.x), Random.Range(spawnAreaMin.y, spawnAreaMax.y));
            if (Physics2D.OverlapCircle(pos, checkRadius, obstacleLayer) == null)
            {
                Instantiate(speedItemPrefab, pos, Quaternion.identity);
                return;
            }
        }
    }
}";

    private string GetCameraFollowCode() => @"using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 8f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

    private void Start()
    {
        if (target == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag(""Player"");
            if (p != null) target = p.transform;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;
        transform.position = Vector3.Lerp(transform.position, target.position + offset, smoothSpeed * Time.deltaTime);
    }
}";

    private string GetGameManagerCode() => @"using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private float targetSurvivalTime = 30f;

    private float remainingTime;
    private bool isEnded;
    private bool isVictory;

    private void Awake()
    {
        Instance = this;
        remainingTime = targetSurvivalTime;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (isEnded)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            isEnded = true;
            isVictory = true;
            Time.timeScale = 0f;
        }
    }

    public void TriggerGameOver()
    {
        if (isEnded) return;
        isEnded = true;
        isVictory = false;
        Time.timeScale = 0f;
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperCenter };
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(Screen.width * 0.5f - 150f, 20f, 300f, 50f), $""남은 시간: {remainingTime:F1}초"", style);

        if (isEnded)
        {
            GUIStyle boxStyle = new GUIStyle(GUI.skin.box) { fontSize = 30, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            boxStyle.normal.textColor = isVictory ? Color.green : Color.red;
            string msg = isVictory ? ""생존 성공! (30초 달성)"" + System.Environment.NewLine + ""[R] 키로 재시작"" : ""게임 오버! (몬스터 충돌)"" + System.Environment.NewLine + ""[R] 키로 재시작"";
            GUI.Box(new Rect(Screen.width * 0.5f - 240f, Screen.height * 0.5f - 75f, 480f, 150f), msg, boxStyle);
        }
    }
}";
}
