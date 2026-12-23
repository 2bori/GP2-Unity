using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class RacingSimulatorEditorWindow : EditorWindow
{
    private Vector2 scrollPos;

    // 5가지 트랙 형태 파라미터
    private int trackTypeIndex = 0;
    private readonly string[] trackTypes = new string[]
    {
        "1. 타원형 스피드웨이 (Oval Speedway)",
        "2. 곡선 테크니컬 서킷 (Wavy Technical)",
        "3. 땅콩형 코너 서킷 (Peanut Circuit)",
        "4. 스타디움 직사각 서킷 (Stadium Rounded Rect)",
        "5. 클로버 S자 서킷 (Clover S-Curve)"
    };
    private float trackRadiusX = 38f;
    private float trackRadiusY = 22f;
    private float trackWidth = 11f;
    private int trackSegments = 96;

    // 방해물 생성 파라미터
    private int obstacleCount = 8;
    private int obstacleStyleIndex = 0;
    private readonly string[] obstacleStyles = new string[]
    {
        "혼합형 (원형 콘 + 사각 바리케이드)",
        "원형 파일런 / 타이어 더미 (Circle)",
        "사각 바리케이드 / 시케인 블록 (Box)"
    };

    // 프리팹(Prefabs) 활용 파라미터
    private GameObject selectedCarPrefab;
    private GameObject selectedTrackPrefab;

    private const string DataFolderPath = "Assets/RacingCarData";
    private const string PrefabFolderPath = "Assets/Prefabs";
    private const string CarPrefabFolder = "Assets/Prefabs/Cars";
    private const string TrackPrefabFolder = "Assets/Prefabs/Tracks";
    private const string ObstaclePrefabFolder = "Assets/Prefabs/Obstacles";

    [MenuItem("Tools/2D 레이싱 시뮬레이터 에디터")]
    public static void ShowWindow()
    {
        RacingSimulatorEditorWindow window = GetWindow<RacingSimulatorEditorWindow>("2D 레이싱 에디터");
        window.minSize = new Vector2(1080f, 640f);
    }

    private void EnsureFolders()
    {
        if (!AssetDatabase.IsValidFolder(DataFolderPath)) AssetDatabase.CreateFolder("Assets", "RacingCarData");
        if (!AssetDatabase.IsValidFolder(PrefabFolderPath)) AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder(CarPrefabFolder)) AssetDatabase.CreateFolder("Assets/Prefabs", "Cars");
        if (!AssetDatabase.IsValidFolder(TrackPrefabFolder)) AssetDatabase.CreateFolder("Assets/Prefabs", "Tracks");
        if (!AssetDatabase.IsValidFolder(ObstaclePrefabFolder)) AssetDatabase.CreateFolder("Assets/Prefabs", "Obstacles");
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(8);
        GUIStyle headerStyle = new GUIStyle(EditorStyles.boldLabel)
        {
            fontSize = 15,
            alignment = TextAnchor.MiddleCenter
        };
        EditorGUILayout.LabelField("2D 레이싱카 (Prefabs + SO + New Input System) 통합 에디터", headerStyle);
        EditorGUILayout.Space(8);

        // 1. 프리팹(Prefabs) 저장 및 스폰 관리 섹션
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("1. 프리팹(Prefabs) 라이브러리 생성 및 씬 배치", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("기본 차량/방해물 프리팹 세트 자동 구축", GUILayout.Height(26)))
        {
            CreateDefaultPrefabLibrary();
        }
        if (GUILayout.Button("현재 씬 트랙 -> 프리팹 저장", GUILayout.Height(26)))
        {
            SaveCurrentTrackAsPrefab();
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(4);

        EditorGUILayout.BeginHorizontal();
        selectedCarPrefab = (GameObject)EditorGUILayout.ObjectField("차량 프리팹 스폰", selectedCarPrefab, typeof(GameObject), false, GUILayout.Width(360));
        if (GUILayout.Button("프리팹으로 AI 차량 스폰", GUILayout.Width(160)))
        {
            SpawnCarFromPrefab(selectedCarPrefab, false);
        }
        if (GUILayout.Button("프리팹으로 플레이어 스폰", GUILayout.Width(170)))
        {
            SpawnCarFromPrefab(selectedCarPrefab, true);
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        selectedTrackPrefab = (GameObject)EditorGUILayout.ObjectField("트랙 프리팹 불러오기", selectedTrackPrefab, typeof(GameObject), false, GUILayout.Width(360));
        if (GUILayout.Button("선택한 트랙 프리팹 씬에 배치", GUILayout.Width(334)))
        {
            SpawnTrackFromPrefab(selectedTrackPrefab);
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(6);

        // 2. 다중 트랙 & 방해물 자동 생성 섹션
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("2. 2D 레이싱 트랙 & 방해물 생성기", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        trackTypeIndex = EditorGUILayout.Popup("트랙 코스 선택", trackTypeIndex, trackTypes, GUILayout.Width(330));
        trackRadiusX = EditorGUILayout.FloatField("가로 반경", trackRadiusX, GUILayout.Width(135));
        trackRadiusY = EditorGUILayout.FloatField("세로 반경", trackRadiusY, GUILayout.Width(135));
        trackWidth = EditorGUILayout.FloatField("도로 폭", trackWidth, GUILayout.Width(135));
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(3);

        EditorGUILayout.BeginHorizontal();
        obstacleStyleIndex = EditorGUILayout.Popup("방해물 종류", obstacleStyleIndex, obstacleStyles, GUILayout.Width(330));
        obstacleCount = EditorGUILayout.IntSlider("방해물 개수", obstacleCount, 0, 24, GUILayout.Width(275));
        if (GUILayout.Button("방해물만 재배치", GUILayout.Width(135)))
        {
            RegenerateObstaclesOnly();
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(5);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("선택한 트랙 & 방해물 생성", GUILayout.Height(26)))
        {
            Generate2DTrack();
        }
        if (GUILayout.Button("기존 트랙 삭제", GUILayout.Width(150), GUILayout.Height(26)))
        {
            DeleteExistingTrack();
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(6);

        // 3. 차량 및 ScriptableObject 에셋 생성 툴바
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("3. 레이싱카 & ScriptableObject 관리 (개별 차량을 프리팹으로 저장 가능)", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("+ 새 AI 차량 & SO 생성", GUILayout.Height(26)))
        {
            CreateNewRacingCarWithSO(false);
        }
        if (GUILayout.Button("+ 새 플레이어 차량 & SO 생성", GUILayout.Height(26)))
        {
            CreateNewRacingCarWithSO(true);
        }
        if (GUILayout.Button("모든 SO 출발선 정렬(0)", GUILayout.Height(26)))
        {
            ResetAllHeadStarts();
        }
        if (GUILayout.Button("모든 SO 스탯 랜덤 배정", GUILayout.Height(26)))
        {
            RandomizeAllCars();
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(6);

        RacingCarSimulator2D[] cars = FindObjectsByType<RacingCarSimulator2D>(FindObjectsSortMode.None);

        if (cars.Length == 0)
        {
            EditorGUILayout.HelpBox("현재 씬(Scene)에 배치된 2D 레이싱카가 없습니다. 프리팹 라이브러리 구축 후 스폰하거나 새 차량을 생성해 주세요.", MessageType.Info);
            return;
        }

        // 테이블 헤더
        EditorGUILayout.BeginHorizontal("box");
        GUILayout.Label("조종 방식", EditorStyles.boldLabel, GUILayout.Width(60));
        GUILayout.Label("차량 오브젝트", EditorStyles.boldLabel, GUILayout.Width(110));
        GUILayout.Label("ScriptableObject", EditorStyles.boldLabel, GUILayout.Width(135));
        GUILayout.Label("가속력", EditorStyles.boldLabel, GUILayout.Width(46));
        GUILayout.Label("최고속", EditorStyles.boldLabel, GUILayout.Width(46));
        GUILayout.Label("회전속", EditorStyles.boldLabel, GUILayout.Width(46));
        GUILayout.Label("연료량", EditorStyles.boldLabel, GUILayout.Width(46));
        GUILayout.Label("드리프트", EditorStyles.boldLabel, GUILayout.Width(46));
        GUILayout.Label("출발전진", EditorStyles.boldLabel, GUILayout.Width(46));
        GUILayout.Label("목표랩", EditorStyles.boldLabel, GUILayout.Width(38));
        GUILayout.Label("프리셋 / 프리팹화 / 삭제", EditorStyles.boldLabel, GUILayout.Width(255));
        EditorGUILayout.EndHorizontal();

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        foreach (RacingCarSimulator2D car in cars)
        {
            if (car == null) continue;

            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.BeginHorizontal();

            GUI.backgroundColor = car.isPlayerControlled ? new Color(0.4f, 0.9f, 0.5f) : Color.white;
            string modeLabel = car.isPlayerControlled ? "플레이어" : "AI 자동";
            if (GUILayout.Button(modeLabel, GUILayout.Width(60)))
            {
                Undo.RecordObject(car, "Toggle Player Control");
                car.isPlayerControlled = !car.isPlayerControlled;
                EditorUtility.SetDirty(car);
            }
            GUI.backgroundColor = Color.white;

            if (GUILayout.Button(car.gameObject.name, GUILayout.Width(110)))
            {
                Selection.activeGameObject = car.gameObject;
                SceneView.FrameLastActiveSceneView();
            }

            EditorGUI.BeginChangeCheck();
            RacingCarData assignedData = (RacingCarData)EditorGUILayout.ObjectField(car.carData, typeof(RacingCarData), false, GUILayout.Width(135));
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(car, "Assign RacingCarData");
                car.carData = assignedData;
                EditorUtility.SetDirty(car);
            }

            if (car.carData != null)
            {
                RacingCarData data = car.carData;
                EditorGUI.BeginChangeCheck();
                float accel = EditorGUILayout.FloatField(data.acceleration, GUILayout.Width(46));
                float maxSpd = EditorGUILayout.FloatField(data.maxSpeed, GUILayout.Width(46));
                float turnSpd = EditorGUILayout.FloatField(data.turnSpeed, GUILayout.Width(46));
                float fuel = EditorGUILayout.FloatField(data.maxFuel, GUILayout.Width(46));
                float drift = EditorGUILayout.FloatField(data.driftAbility, GUILayout.Width(46));
                float headStart = EditorGUILayout.FloatField(data.startingHeadStart, GUILayout.Width(46));
                int laps = EditorGUILayout.IntField(data.targetLaps, GUILayout.Width(38));

                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(data, "Edit RacingCarData Asset");
                    data.acceleration = accel;
                    data.maxSpeed = maxSpd;
                    data.turnSpeed = turnSpd;
                    data.maxFuel = fuel;
                    data.driftAbility = Mathf.Clamp01(drift);
                    data.startingHeadStart = headStart;
                    data.targetLaps = Mathf.Max(1, laps);
                    EditorUtility.SetDirty(data);
                }

                if (GUILayout.Button("스피드", GUILayout.Width(46)))
                {
                    ApplyPresetToSO(data, 11f, 26f, 100f, 160f, 0.35f, data.startingHeadStart);
                }
                if (GUILayout.Button("드리프트", GUILayout.Width(52)))
                {
                    ApplyPresetToSO(data, 13f, 21f, 155f, 170f, 0.9f, data.startingHeadStart);
                }
                if (GUILayout.Button("선발+5", GUILayout.Width(46)))
                {
                    ApplyPresetToSO(data, data.acceleration, data.maxSpeed, data.turnSpeed, data.maxFuel, data.driftAbility, 5f);
                }
            }
            else
            {
                if (GUILayout.Button("신규 SO 에셋 생성 및 연결", GUILayout.Width(495)))
                {
                    RacingCarData newData = CreateRacingCarDataAsset(car.gameObject.name + "_Data", 11f, 22f, 135f, 160f, 0.6f, 0f);
                    Undo.RecordObject(car, "Link New RacingCarData");
                    car.carData = newData;
                    EditorUtility.SetDirty(car);
                }
            }

            // 개별 차량을 프리팹 에셋으로 저장하는 버튼
            GUI.backgroundColor = new Color(0.6f, 0.85f, 1f);
            if (GUILayout.Button("프리팹 저장", GUILayout.Width(68)))
            {
                SaveCarAsPrefab(car.gameObject);
            }
            GUI.backgroundColor = Color.white;

            if (GUILayout.Button("X", GUILayout.Width(24)))
            {
                Undo.DestroyObjectImmediate(car.gameObject);
                GUIUtility.ExitGUI();
            }

            EditorGUILayout.EndHorizontal();

            if (Application.isPlaying && car.carData != null)
            {
                EditorGUILayout.Space(2);
                EditorGUILayout.BeginHorizontal();

                float spdRatio = Mathf.Clamp01(Mathf.Abs(car.currentSpeed) / Mathf.Max(0.1f, car.carData.maxSpeed));
                Rect spdRect = EditorGUILayout.GetControlRect(false, 15, GUILayout.Width(320));
                EditorGUI.ProgressBar(spdRect, spdRatio, $"속도: {car.currentSpeed:F1} / {car.carData.maxSpeed:F1}");

                float fuelRatio = Mathf.Clamp01(car.currentFuel / Mathf.Max(0.1f, car.carData.maxFuel));
                Rect fuelRect = EditorGUILayout.GetControlRect(false, 15, GUILayout.Width(320));
                EditorGUI.ProgressBar(fuelRect, fuelRatio, $"연료: {car.currentFuel:F1} / {car.carData.maxFuel:F1}");

                string roleTag = car.isPlayerControlled ? "[P1]" : "[AI]";
                string lapInfo = $"랩: {car.completedLaps} / {car.carData.targetLaps}바퀴";
                string status = car.isFinished ? "[완주 정지!]" : (car.currentFuel <= 0f ? "[연료 고갈]" : (car.isDrifting ? "[드리프트]" : "[주행중]"));
                GUILayout.Label($"{roleTag} {lapInfo}  {status}", EditorStyles.boldLabel);

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.EndScrollView();

        if (Application.isPlaying)
        {
            Repaint();
        }
    }

    // --- 프리팹 생성 및 스폰 로직 ---

    private void CreateDefaultPrefabLibrary()
    {
        EnsureFolders();

        // 1. 4종의 차량 타입별 SO + Prefab 생성
        CreateCarPrefabPreset("Car_Speedster", new Color(0.95f, 0.25f, 0.25f), false, 11f, 27f, 105f, 165f, 0.35f, 0f);
        CreateCarPrefabPreset("Car_Drifter", new Color(0.25f, 0.65f, 1f), false, 13.5f, 21.5f, 160f, 175f, 0.92f, 0f);
        CreateCarPrefabPreset("Car_HeadStarter", new Color(1f, 0.8f, 0.15f), false, 10.5f, 21f, 130f, 180f, 0.55f, 5f);
        GameObject playerPrefab = CreateCarPrefabPreset("Car_Player", new Color(0.25f, 0.95f, 0.45f), true, 12.5f, 24f, 145f, 185f, 0.72f, 0f);

        selectedCarPrefab = playerPrefab;

        // 2. 방해물 프리팹 2종 (원형 콘 / 사각 바리케이드) 생성
        CreateObstaclePrefabs();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("프리팹 구축 완료", "Assets/Prefabs/Cars 및 Assets/Prefabs/Obstacles 폴더에 기본 프리팹과 ScriptableObject 세트가 생성되었습니다.", "확인");
    }

    private GameObject CreateCarPrefabPreset(string prefabName, Color color, bool isPlayer, float accel, float maxSpd, float turnSpd, float fuel, float drift, float headStart)
    {
        RacingCarData so = CreateRacingCarDataAsset($"{prefabName}_Data", accel, maxSpd, turnSpd, fuel, drift, headStart);

        GameObject tempObj = new GameObject(prefabName);
        SpriteRenderer sr = tempObj.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        sr.color = color;
        tempObj.transform.localScale = new Vector3(0.6f, 1.2f, 1f);

        RacingCarSimulator2D sim = tempObj.AddComponent<RacingCarSimulator2D>();
        sim.isPlayerControlled = isPlayer;
        sim.carData = so;

        string prefabPath = $"{CarPrefabFolder}/{prefabName}.prefab";
        GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(tempObj, prefabPath);
        DestroyImmediate(tempObj);
        return savedPrefab;
    }

    private void CreateObstaclePrefabs()
    {
        // 원형 파일런 콘 프리팹
        GameObject coneObj = new GameObject("Obstacle_Cone");
        SpriteRenderer coneSr = coneObj.AddComponent<SpriteRenderer>();
        coneSr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        coneSr.color = new Color(1f, 0.55f, 0.1f);
        coneObj.transform.localScale = new Vector3(1.6f, 1.6f, 1f);
        CircleCollider2D circleCol = coneObj.AddComponent<CircleCollider2D>();
        circleCol.radius = 0.45f;
        PrefabUtility.SaveAsPrefabAsset(coneObj, $"{ObstaclePrefabFolder}/Obstacle_Cone.prefab");
        DestroyImmediate(coneObj);

        // 사각 바리케이드 프리팹
        GameObject barObj = new GameObject("Obstacle_Barricade");
        SpriteRenderer barSr = barObj.AddComponent<SpriteRenderer>();
        barSr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        barSr.color = new Color(0.95f, 0.85f, 0.15f);
        barObj.transform.localScale = new Vector3(2.5f, 0.9f, 1f);
        BoxCollider2D boxCol = barObj.AddComponent<BoxCollider2D>();
        boxCol.size = new Vector2(0.95f, 0.95f);
        PrefabUtility.SaveAsPrefabAsset(barObj, $"{ObstaclePrefabFolder}/Obstacle_Barricade.prefab");
        DestroyImmediate(barObj);
    }

    private void SaveCarAsPrefab(GameObject carObj)
    {
        EnsureFolders();
        string uniquePath = AssetDatabase.GenerateUniqueAssetPath($"{CarPrefabFolder}/{carObj.name}.prefab");
        GameObject saved = PrefabUtility.SaveAsPrefabAssetAndConnect(carObj, uniquePath, InteractionMode.UserAction);
        selectedCarPrefab = saved;
        AssetDatabase.SaveAssets();
        EditorGUIUtility.PingObject(saved);
    }

    private void SaveCurrentTrackAsPrefab()
    {
        GameObject trackObj = GameObject.Find("RacingTrack_2D");
        if (trackObj == null)
        {
            EditorUtility.DisplayDialog("알림", "현재 씬에 'RacingTrack_2D' 오브젝트가 없습니다. 먼저 트랙을 생성해 주세요.", "확인");
            return;
        }

        EnsureFolders();
        string trackName = $"Track_Preset_{trackTypeIndex + 1}";
        string uniquePath = AssetDatabase.GenerateUniqueAssetPath($"{TrackPrefabFolder}/{trackName}.prefab");
        GameObject saved = PrefabUtility.SaveAsPrefabAssetAndConnect(trackObj, uniquePath, InteractionMode.UserAction);
        selectedTrackPrefab = saved;
        AssetDatabase.SaveAssets();
        EditorGUIUtility.PingObject(saved);
    }

    private void SpawnCarFromPrefab(GameObject prefab, bool overrideAsPlayer)
    {
        if (prefab == null)
        {
            EditorUtility.DisplayDialog("알림", "스폰할 차량 프리팹을 먼저 선택하거나 '기본 차량/방해물 프리팹 세트 자동 구축'을 실행해 주세요.", "확인");
            return;
        }

        int count = FindObjectsByType<RacingCarSimulator2D>(FindObjectsSortMode.None).Length + 1;
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        Undo.RegisterCreatedObjectUndo(instance, "Spawn Car From Prefab");
        instance.name = $"{prefab.name}_{count}";

        PositionCarAtStartLine(instance, count);

        RacingCarSimulator2D sim = instance.GetComponent<RacingCarSimulator2D>();
        if (sim != null)
        {
            sim.isPlayerControlled = overrideAsPlayer;
            EditorUtility.SetDirty(sim);
        }

        Selection.activeGameObject = instance;
    }

    private void SpawnTrackFromPrefab(GameObject trackPrefab)
    {
        if (trackPrefab == null)
        {
            EditorUtility.DisplayDialog("알림", "배치할 트랙 프리팹을 선택해 주세요.", "확인");
            return;
        }

        DeleteExistingTrack();
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(trackPrefab);
        Undo.RegisterCreatedObjectUndo(instance, "Spawn Track From Prefab");
        instance.name = "RacingTrack_2D";
        Selection.activeGameObject = instance;
        SceneView.FrameLastActiveSceneView();
    }

    // --- 트랙 및 방해물 생성 로직 ---

    private Vector2 GetTrackCenterPoint(float angle)
    {
        switch (trackTypeIndex)
        {
            case 0:
                return new Vector2(Mathf.Cos(angle) * trackRadiusX, Mathf.Sin(angle) * trackRadiusY);
            case 1:
                float wave1 = Mathf.Sin(angle * 3f) * (trackWidth * 0.55f);
                return new Vector2(Mathf.Cos(angle) * (trackRadiusX + wave1), Mathf.Sin(angle) * (trackRadiusY + wave1));
            case 2:
                float peanutScale = 1f - 0.35f * Mathf.Pow(Mathf.Sin(angle), 2f);
                return new Vector2(Mathf.Cos(angle) * trackRadiusX, Mathf.Sin(angle) * trackRadiusY * peanutScale);
            case 3:
                float cosA = Mathf.Cos(angle);
                float sinA = Mathf.Sin(angle);
                float n = 0.45f;
                float sx = Mathf.Sign(cosA) * Mathf.Pow(Mathf.Abs(cosA), n) * trackRadiusX;
                float sy = Mathf.Sign(sinA) * Mathf.Pow(Mathf.Abs(sinA), n) * trackRadiusY;
                return new Vector2(sx, sy);
            case 4:
                float clover = Mathf.Cos(angle * 4f) * (trackWidth * 0.45f);
                return new Vector2(Mathf.Cos(angle) * (trackRadiusX + clover), Mathf.Sin(angle) * (trackRadiusY + clover));
            default:
                return new Vector2(Mathf.Cos(angle) * trackRadiusX, Mathf.Sin(angle) * trackRadiusY);
        }
    }

    private void DeleteExistingTrack()
    {
        GameObject existing = GameObject.Find("RacingTrack_2D");
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing);
        }
    }

    private void Generate2DTrack()
    {
        DeleteExistingTrack();

        GameObject trackRoot = new GameObject("RacingTrack_2D");
        Undo.RegisterCreatedObjectUndo(trackRoot, "Generate 2D Racing Track");

        List<Vector2> centerPoints = new List<Vector2>();
        List<Vector2> outerPoints = new List<Vector2>();
        List<Vector2> innerPoints = new List<Vector2>();
        float halfWidth = trackWidth * 0.5f;

        for (int i = 0; i <= trackSegments; i++)
        {
            float angle = (i / (float)trackSegments) * Mathf.PI * 2f;
            centerPoints.Add(GetTrackCenterPoint(angle));
        }

        for (int i = 0; i <= trackSegments; i++)
        {
            Vector2 prev = centerPoints[(i - 1 + trackSegments) % trackSegments];
            Vector2 next = centerPoints[(i + 1) % trackSegments];
            Vector2 tangent = (next - prev).normalized;
            Vector2 outwardNormal = new Vector2(tangent.y, -tangent.x);

            outerPoints.Add(centerPoints[i] + outwardNormal * halfWidth);
            innerPoints.Add(centerPoints[i] - outwardNormal * halfWidth);
        }

        CreateTrackWall("OuterWall", trackRoot.transform, outerPoints, new Color(0.95f, 0.25f, 0.25f));
        CreateTrackWall("InnerWall", trackRoot.transform, innerPoints, new Color(0.25f, 0.65f, 1f));

        Vector2 startCenter = centerPoints[0];
        Vector2 startTangent = (centerPoints[1] - centerPoints[trackSegments - 1]).normalized;

        GameObject startLine = new GameObject("StartLine");
        startLine.transform.SetParent(trackRoot.transform);
        startLine.transform.position = new Vector3(startCenter.x, startCenter.y, 0f);
        startLine.transform.up = startTangent;

        LineRenderer startLr = startLine.AddComponent<LineRenderer>();
        startLr.useWorldSpace = false;
        startLr.positionCount = 2;
        startLr.SetPosition(0, new Vector3(-halfWidth, 0f, 0f));
        startLr.SetPosition(1, new Vector3(halfWidth, 0f, 0f));
        startLr.startWidth = 0.4f;
        startLr.endWidth = 0.4f;
        startLr.material = new Material(Shader.Find("Sprites/Default"));
        startLr.startColor = Color.white;
        startLr.endColor = Color.white;

        GenerateObstaclesOnTrack(trackRoot.transform, centerPoints, halfWidth);

        Selection.activeGameObject = trackRoot;
        SceneView.FrameLastActiveSceneView();
    }

    private void RegenerateObstaclesOnly()
    {
        GameObject trackRoot = GameObject.Find("RacingTrack_2D");
        if (trackRoot == null)
        {
            Generate2DTrack();
            return;
        }

        Transform oldObstacles = trackRoot.transform.Find("TrackObstacles");
        if (oldObstacles != null)
        {
            Undo.DestroyObjectImmediate(oldObstacles.gameObject);
        }

        List<Vector2> centerPoints = new List<Vector2>();
        for (int i = 0; i <= trackSegments; i++)
        {
            float angle = (i / (float)trackSegments) * Mathf.PI * 2f;
            centerPoints.Add(GetTrackCenterPoint(angle));
        }

        GenerateObstaclesOnTrack(trackRoot.transform, centerPoints, trackWidth * 0.5f);
    }

    private void GenerateObstaclesOnTrack(Transform trackParent, List<Vector2> centerPoints, float halfWidth)
    {
        if (obstacleCount <= 0) return;

        GameObject obstacleRoot = new GameObject("TrackObstacles");
        obstacleRoot.transform.SetParent(trackParent);
        Undo.RegisterCreatedObjectUndo(obstacleRoot, "Generate Track Obstacles");

        // 저장된 방해물 프리팹이 있으면 우선 활용
        GameObject conePrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{ObstaclePrefabFolder}/Obstacle_Cone.prefab");
        GameObject barPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{ObstaclePrefabFolder}/Obstacle_Barricade.prefab");

        Sprite defaultSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        Sprite boxSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        float startSafeMargin = 0.08f;
        float usableSpan = 1f - (startSafeMargin * 2f);

        for (int i = 0; i < obstacleCount; i++)
        {
            float t = startSafeMargin + (usableSpan * (i + 0.5f) / obstacleCount);
            int segIndex = Mathf.Clamp(Mathf.FloorToInt(t * trackSegments), 1, trackSegments - 1);

            Vector2 center = centerPoints[segIndex];
            Vector2 tangent = (centerPoints[(segIndex + 1) % trackSegments] - centerPoints[(segIndex - 1 + trackSegments) % trackSegments]).normalized;
            Vector2 normal = new Vector2(tangent.y, -tangent.x);

            float lateralOffset = ((i % 3) - 1) * (halfWidth * 0.52f);
            Vector2 spawnPos = center + normal * lateralOffset;

            bool isCircle = (obstacleStyleIndex == 1) || (obstacleStyleIndex == 0 && i % 2 == 0);
            GameObject targetPrefab = isCircle ? conePrefab : barPrefab;
            GameObject obs;

            if (targetPrefab != null)
            {
                obs = (GameObject)PrefabUtility.InstantiatePrefab(targetPrefab, obstacleRoot.transform);
                obs.name = $"Obstacle_{i + 1}_{targetPrefab.name}";
                obs.transform.position = new Vector3(spawnPos.x, spawnPos.y, 0f);
                obs.transform.up = tangent;
            }
            else
            {
                obs = new GameObject($"Obstacle_{i + 1}_{(isCircle ? "Cone" : "Barricade")}");
                obs.transform.SetParent(obstacleRoot.transform);
                obs.transform.position = new Vector3(spawnPos.x, spawnPos.y, 0f);
                obs.transform.up = tangent;

                SpriteRenderer sr = obs.AddComponent<SpriteRenderer>();
                if (isCircle)
                {
                    sr.sprite = defaultSprite;
                    sr.color = new Color(1f, 0.55f, 0.1f);
                    float diameter = Mathf.Clamp(trackWidth * 0.18f, 1.1f, 2.2f);
                    obs.transform.localScale = new Vector3(diameter, diameter, 1f);
                    CircleCollider2D col = obs.AddComponent<CircleCollider2D>();
                    col.radius = 0.45f;
                }
                else
                {
                    sr.sprite = boxSprite;
                    sr.color = new Color(0.95f, 0.85f, 0.15f);
                    float barWidth = Mathf.Clamp(trackWidth * 0.28f, 1.8f, 3.2f);
                    obs.transform.localScale = new Vector3(barWidth, 0.9f, 1f);
                    BoxCollider2D col = obs.AddComponent<BoxCollider2D>();
                    col.size = new Vector2(0.95f, 0.95f);
                }
            }
        }
    }

    private void CreateTrackWall(string wallName, Transform parent, List<Vector2> points, Color lineColor)
    {
        GameObject wallObj = new GameObject(wallName);
        wallObj.transform.SetParent(parent);

        EdgeCollider2D edge = wallObj.AddComponent<EdgeCollider2D>();
        edge.points = points.ToArray();

        LineRenderer lr = wallObj.AddComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.positionCount = points.Count;
        for (int i = 0; i < points.Count; i++)
        {
            lr.SetPosition(i, new Vector3(points[i].x, points[i].y, 0f));
        }
        lr.startWidth = 0.45f;
        lr.endWidth = 0.45f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = lineColor;
        lr.endColor = lineColor;
    }

    private RacingCarData CreateRacingCarDataAsset(string assetName, float accel, float maxSpd, float turnSpd, float fuel, float drift, float headStart)
    {
        EnsureFolders();

        RacingCarData asset = ScriptableObject.CreateInstance<RacingCarData>();
        asset.acceleration = accel;
        asset.maxSpeed = maxSpd;
        asset.turnSpeed = turnSpd;
        asset.maxFuel = fuel;
        asset.driftAbility = drift;
        asset.startingHeadStart = headStart;
        asset.targetLaps = 3;

        string uniquePath = AssetDatabase.GenerateUniqueAssetPath($"{DataFolderPath}/{assetName}.asset");
        AssetDatabase.CreateAsset(asset, uniquePath);
        AssetDatabase.SaveAssets();
        return asset;
    }

    private void CreateNewRacingCarWithSO(bool isPlayer)
    {
        int count = FindObjectsByType<RacingCarSimulator2D>(FindObjectsSortMode.None).Length + 1;
        string carName = isPlayer ? $"PlayerCar_2D_{count}" : $"AICar_2D_{count}";

        RacingCarData dataAsset = isPlayer
            ? CreateRacingCarDataAsset($"{carName}_Data", 12f, 23f, 145f, 180f, 0.7f, 0f)
            : CreateRacingCarDataAsset(
                $"{carName}_Data",
                Mathf.Round(Random.Range(9f, 14f) * 10f) / 10f,
                Mathf.Round(Random.Range(18f, 26f) * 10f) / 10f,
                Mathf.Round(Random.Range(120f, 165f)),
                Mathf.Round(Random.Range(150f, 200f)),
                Mathf.Round(Random.Range(0.35f, 0.9f) * 100f) / 100f,
                (count % 2 == 0) ? 3f : 0f
            );

        GameObject carObj = new GameObject(carName);
        Undo.RegisterCreatedObjectUndo(carObj, "Create 2D Racing Car");

        SpriteRenderer sr = carObj.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        sr.color = isPlayer ? Color.green : Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.8f, 1f);
        carObj.transform.localScale = new Vector3(0.6f, 1.2f, 1f);

        PositionCarAtStartLine(carObj, count);

        RacingCarSimulator2D sim = carObj.AddComponent<RacingCarSimulator2D>();
        sim.isPlayerControlled = isPlayer;
        sim.carData = dataAsset;

        Selection.activeGameObject = carObj;
    }

    private void PositionCarAtStartLine(GameObject carObj, int index)
    {
        GameObject startLine = GameObject.Find("StartLine");
        if (startLine != null)
        {
            float offset = ((index - 1) % 4 - 1.5f) * 1.6f;
            carObj.transform.position = startLine.transform.position + startLine.transform.right * offset;
            carObj.transform.rotation = startLine.transform.rotation;
        }
        else
        {
            carObj.transform.position = new Vector3((index - 1) * 1.5f, 0f, 0f);
            carObj.transform.rotation = Quaternion.identity;
        }
    }

    private void ApplyPresetToSO(RacingCarData data, float accel, float maxSpd, float turnSpd, float fuel, float drift, float headStart)
    {
        Undo.RecordObject(data, "Apply Preset to SO");
        data.acceleration = accel;
        data.maxSpeed = maxSpd;
        data.turnSpeed = turnSpd;
        data.maxFuel = fuel;
        data.driftAbility = drift;
        data.startingHeadStart = headStart;
        EditorUtility.SetDirty(data);
        AssetDatabase.SaveAssets();
    }

    private void ResetAllHeadStarts()
    {
        RacingCarSimulator2D[] cars = FindObjectsByType<RacingCarSimulator2D>(FindObjectsSortMode.None);
        foreach (var car in cars)
        {
            if (car.carData == null) continue;
            Undo.RecordObject(car.carData, "Reset SO HeadStarts");
            car.carData.startingHeadStart = 0f;
            EditorUtility.SetDirty(car.carData);
        }
        AssetDatabase.SaveAssets();
    }

    private void RandomizeAllCars()
    {
        RacingCarSimulator2D[] cars = FindObjectsByType<RacingCarSimulator2D>(FindObjectsSortMode.None);
        foreach (var car in cars)
        {
            if (car.carData == null) continue;
            Undo.RecordObject(car.carData, "Randomize SO Stats");
            car.carData.acceleration = Mathf.Round(Random.Range(8f, 15f) * 10f) / 10f;
            car.carData.maxSpeed = Mathf.Round(Random.Range(18f, 28f) * 10f) / 10f;
            car.carData.turnSpeed = Mathf.Round(Random.Range(110f, 165f));
            car.carData.maxFuel = Mathf.Round(Random.Range(150f, 210f));
            car.carData.driftAbility = Mathf.Round(Random.Range(0.25f, 0.95f) * 100f) / 100f;
            car.carData.startingHeadStart = Mathf.Round(Random.Range(0f, 6f) * 10f) / 10f;
            EditorUtility.SetDirty(car.carData);
        }
        AssetDatabase.SaveAssets();
    }
}
