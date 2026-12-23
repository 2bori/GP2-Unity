using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class RacingSimulatorEditorWindow : EditorWindow
{
    private Vector2 scrollPos;

    private int trackTypeIndex = 0;
    private readonly string[] trackTypes = new string[] { "타원형 서킷 (Oval)", "곡선 테크니컬 서킷 (Wavy Circuit)" };
    private float trackRadiusX = 35f;
    private float trackRadiusY = 20f;
    private float trackWidth = 10f;
    private int trackSegments = 64;

    private const string DataFolderPath = "Assets/RacingCarData";

    [MenuItem("Tools/2D 레이싱 시뮬레이터 에디터")]
    public static void ShowWindow()
    {
        RacingSimulatorEditorWindow window = GetWindow<RacingSimulatorEditorWindow>("2D 레이싱 에디터");
        window.minSize = new Vector2(1040f, 540f);
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(8);
        GUIStyle headerStyle = new GUIStyle(EditorStyles.boldLabel)
        {
            fontSize = 15,
            alignment = TextAnchor.MiddleCenter
        };
        EditorGUILayout.LabelField("2D 레이싱카 (플레이어 + AI 시뮬레이터) & 트랙 통합 에디터", headerStyle);
        EditorGUILayout.Space(8);

        // 1. 트랙 자동 생성 섹션
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("1. 2D 레이싱 트랙 자동 생성기", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        trackTypeIndex = EditorGUILayout.Popup("트랙 형태", trackTypeIndex, trackTypes, GUILayout.Width(280));
        trackRadiusX = EditorGUILayout.FloatField("가로 반경", trackRadiusX, GUILayout.Width(140));
        trackRadiusY = EditorGUILayout.FloatField("세로 반경", trackRadiusY, GUILayout.Width(140));
        trackWidth = EditorGUILayout.FloatField("도로 폭", trackWidth, GUILayout.Width(140));
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(4);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("2D 트랙 & 출발선 자동 생성", GUILayout.Height(28)))
        {
            Generate2DTrack();
        }
        if (GUILayout.Button("기존 트랙 삭제", GUILayout.Width(140), GUILayout.Height(28)))
        {
            DeleteExistingTrack();
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(6);

        // 2. 차량 및 ScriptableObject 에셋 생성 툴바
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("2. 레이싱카 & ScriptableObject 데이터 관리 (플레이어 조작: WASD / 방향키 + Space 드리프트)", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("+ AI 레이싱카 & SO 생성", GUILayout.Height(28)))
        {
            CreateNewRacingCarWithSO(false);
        }
        if (GUILayout.Button("+ 플레이어 레이싱카 & SO 생성", GUILayout.Height(28)))
        {
            CreateNewRacingCarWithSO(true);
        }
        if (GUILayout.Button("모든 SO 출발선 정렬(0)", GUILayout.Height(28)))
        {
            ResetAllHeadStarts();
        }
        if (GUILayout.Button("모든 SO 스탯 랜덤 배정", GUILayout.Height(28)))
        {
            RandomizeAllCars();
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(6);

        RacingCarSimulator2D[] cars = FindObjectsByType<RacingCarSimulator2D>(FindObjectsSortMode.None);

        if (cars.Length == 0)
        {
            EditorGUILayout.HelpBox("현재 씬(Scene)에 배치된 2D 레이싱카가 없습니다. 트랙 생성 후 AI 또는 플레이어 레이싱카를 생성해 주세요.", MessageType.Info);
            return;
        }

        // 테이블 헤더
        EditorGUILayout.BeginHorizontal("box");
        GUILayout.Label("조종 방식", EditorStyles.boldLabel, GUILayout.Width(65));
        GUILayout.Label("차량 오브젝트", EditorStyles.boldLabel, GUILayout.Width(115));
        GUILayout.Label("ScriptableObject 데이터", EditorStyles.boldLabel, GUILayout.Width(145));
        GUILayout.Label("가속력", EditorStyles.boldLabel, GUILayout.Width(50));
        GUILayout.Label("최고속도", EditorStyles.boldLabel, GUILayout.Width(50));
        GUILayout.Label("회전속도", EditorStyles.boldLabel, GUILayout.Width(50));
        GUILayout.Label("연료량", EditorStyles.boldLabel, GUILayout.Width(50));
        GUILayout.Label("드리프트", EditorStyles.boldLabel, GUILayout.Width(50));
        GUILayout.Label("출발전진", EditorStyles.boldLabel, GUILayout.Width(50));
        GUILayout.Label("목표랩", EditorStyles.boldLabel, GUILayout.Width(42));
        GUILayout.Label("SO 프리셋 / 삭제", EditorStyles.boldLabel, GUILayout.Width(185));
        EditorGUILayout.EndHorizontal();

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        foreach (RacingCarSimulator2D car in cars)
        {
            if (car == null) continue;

            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.BeginHorizontal();

            // 조종 방식 전환 버튼 (플레이어 <-> AI)
            GUI.backgroundColor = car.isPlayerControlled ? new Color(0.4f, 0.9f, 0.5f) : Color.white;
            string modeLabel = car.isPlayerControlled ? "플레이어" : "AI 자동";
            if (GUILayout.Button(modeLabel, GUILayout.Width(65)))
            {
                Undo.RecordObject(car, "Toggle Player Control");
                car.isPlayerControlled = !car.isPlayerControlled;
                EditorUtility.SetDirty(car);
            }
            GUI.backgroundColor = Color.white;

            if (GUILayout.Button(car.gameObject.name, GUILayout.Width(115)))
            {
                Selection.activeGameObject = car.gameObject;
                SceneView.FrameLastActiveSceneView();
            }

            EditorGUI.BeginChangeCheck();
            RacingCarData assignedData = (RacingCarData)EditorGUILayout.ObjectField(car.carData, typeof(RacingCarData), false, GUILayout.Width(145));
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
                float accel = EditorGUILayout.FloatField(data.acceleration, GUILayout.Width(50));
                float maxSpd = EditorGUILayout.FloatField(data.maxSpeed, GUILayout.Width(50));
                float turnSpd = EditorGUILayout.FloatField(data.turnSpeed, GUILayout.Width(50));
                float fuel = EditorGUILayout.FloatField(data.maxFuel, GUILayout.Width(50));
                float drift = EditorGUILayout.FloatField(data.driftAbility, GUILayout.Width(50));
                float headStart = EditorGUILayout.FloatField(data.startingHeadStart, GUILayout.Width(50));
                int laps = EditorGUILayout.IntField(data.targetLaps, GUILayout.Width(42));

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
                    ApplyPresetToSO(data, 11f, 26f, 100f, 140f, 0.35f, data.startingHeadStart);
                }
                if (GUILayout.Button("드리프트", GUILayout.Width(52)))
                {
                    ApplyPresetToSO(data, 13f, 21f, 155f, 150f, 0.9f, data.startingHeadStart);
                }
                if (GUILayout.Button("선발+5", GUILayout.Width(46)))
                {
                    ApplyPresetToSO(data, data.acceleration, data.maxSpeed, data.turnSpeed, data.maxFuel, data.driftAbility, 5f);
                }
            }
            else
            {
                if (GUILayout.Button("신규 SO 에셋 생성 및 연결", GUILayout.Width(535)))
                {
                    RacingCarData newData = CreateRacingCarDataAsset(car.gameObject.name + "_Data");
                    Undo.RecordObject(car, "Link New RacingCarData");
                    car.carData = newData;
                    EditorUtility.SetDirty(car);
                }
            }

            if (GUILayout.Button("X", GUILayout.Width(25)))
            {
                Undo.DestroyObjectImmediate(car.gameObject);
                GUIUtility.ExitGUI();
            }

            EditorGUILayout.EndHorizontal();

            // 플레이 모드 실시간 상태 모니터링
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

    private RacingCarData CreateRacingCarDataAsset(string assetName)
    {
        if (!AssetDatabase.IsValidFolder(DataFolderPath))
        {
            AssetDatabase.CreateFolder("Assets", "RacingCarData");
        }

        RacingCarData asset = ScriptableObject.CreateInstance<RacingCarData>();
        asset.acceleration = Mathf.Round(Random.Range(9f, 14f) * 10f) / 10f;
        asset.maxSpeed = Mathf.Round(Random.Range(18f, 26f) * 10f) / 10f;
        asset.turnSpeed = Mathf.Round(Random.Range(110f, 160f));
        asset.maxFuel = Mathf.Round(Random.Range(130f, 180f));
        asset.driftAbility = Mathf.Round(Random.Range(0.3f, 0.9f) * 100f) / 100f;
        asset.startingHeadStart = 0f;
        asset.targetLaps = 3;

        string uniquePath = AssetDatabase.GenerateUniqueAssetPath($"{DataFolderPath}/{assetName}.asset");
        AssetDatabase.CreateAsset(asset, uniquePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return asset;
    }

    private void CreateNewRacingCarWithSO(bool isPlayer)
    {
        int count = FindObjectsByType<RacingCarSimulator2D>(FindObjectsSortMode.None).Length + 1;
        string carName = isPlayer ? $"PlayerCar_2D_{count}" : $"AICar_2D_{count}";

        RacingCarData dataAsset = CreateRacingCarDataAsset($"{carName}_Data");
        if (isPlayer)
        {
            dataAsset.acceleration = 12f;
            dataAsset.maxSpeed = 23f;
            dataAsset.turnSpeed = 140f;
            dataAsset.maxFuel = 160f;
            dataAsset.driftAbility = 0.7f;
            dataAsset.startingHeadStart = 0f;
        }
        else
        {
            dataAsset.startingHeadStart = (count % 2 == 0) ? 3f : 0f;
        }
        EditorUtility.SetDirty(dataAsset);
        AssetDatabase.SaveAssets();

        GameObject carObj = new GameObject(carName);
        Undo.RegisterCreatedObjectUndo(carObj, "Create 2D Racing Car");

        SpriteRenderer sr = carObj.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        sr.color = isPlayer ? Color.green : Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.8f, 1f);
        carObj.transform.localScale = new Vector3(0.6f, 1.2f, 1f);

        GameObject startLine = GameObject.Find("StartLine");
        if (startLine != null)
        {
            float offset = ((count - 1) % 4 - 1.5f) * 1.6f;
            carObj.transform.position = startLine.transform.position + new Vector3(offset, 0f, 0f);
        }
        else
        {
            carObj.transform.position = new Vector3((count - 1) * 1.5f, 0f, 0f);
        }

        carObj.transform.rotation = Quaternion.identity;

        RacingCarSimulator2D sim = carObj.AddComponent<RacingCarSimulator2D>();
        sim.isPlayerControlled = isPlayer;
        sim.carData = dataAsset;

        Selection.activeGameObject = carObj;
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
            car.carData.turnSpeed = Mathf.Round(Random.Range(90f, 160f));
            car.carData.maxFuel = Mathf.Round(Random.Range(130f, 190f));
            car.carData.driftAbility = Mathf.Round(Random.Range(0.2f, 0.95f) * 100f) / 100f;
            car.carData.startingHeadStart = Mathf.Round(Random.Range(0f, 6f) * 10f) / 10f;
            EditorUtility.SetDirty(car.carData);
        }
        AssetDatabase.SaveAssets();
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

        List<Vector2> outerPoints = new List<Vector2>();
        List<Vector2> innerPoints = new List<Vector2>();
        float halfWidth = trackWidth * 0.5f;

        for (int i = 0; i <= trackSegments; i++)
        {
            float angle = (i / (float)trackSegments) * Mathf.PI * 2f;
            float wave = (trackTypeIndex == 1) ? Mathf.Sin(angle * 3f) * (trackWidth * 0.45f) : 0f;

            float rxOuter = trackRadiusX + halfWidth + wave;
            float ryOuter = trackRadiusY + halfWidth + wave;
            outerPoints.Add(new Vector2(Mathf.Cos(angle) * rxOuter, Mathf.Sin(angle) * ryOuter));

            float rxInner = Mathf.Max(2f, trackRadiusX - halfWidth + wave);
            float ryInner = Mathf.Max(2f, trackRadiusY - halfWidth + wave);
            innerPoints.Add(new Vector2(Mathf.Cos(angle) * rxInner, Mathf.Sin(angle) * ryInner));
        }

        CreateTrackWall("OuterWall", trackRoot.transform, outerPoints, new Color(0.9f, 0.25f, 0.25f));
        CreateTrackWall("InnerWall", trackRoot.transform, innerPoints, new Color(0.25f, 0.6f, 0.95f));

        GameObject startLine = new GameObject("StartLine");
        startLine.transform.SetParent(trackRoot.transform);
        startLine.transform.position = new Vector3(trackRadiusX, 0f, 0f);

        LineRenderer startLr = startLine.AddComponent<LineRenderer>();
        startLr.useWorldSpace = false;
        startLr.positionCount = 2;
        startLr.SetPosition(0, new Vector3(-halfWidth, 0f, 0f));
        startLr.SetPosition(1, new Vector3(halfWidth, 0f, 0f));
        startLr.startWidth = 0.35f;
        startLr.endWidth = 0.35f;
        startLr.material = new Material(Shader.Find("Sprites/Default"));
        startLr.startColor = Color.white;
        startLr.endColor = Color.white;

        Selection.activeGameObject = trackRoot;
        SceneView.FrameLastActiveSceneView();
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
        lr.startWidth = 0.4f;
        lr.endWidth = 0.4f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = lineColor;
        lr.endColor = lineColor;
    }
}
