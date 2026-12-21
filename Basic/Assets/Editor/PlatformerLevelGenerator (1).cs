using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class PlatformerLevelGenerator : EditorWindow
{
    [MenuItem("Tools/Generate 2D Platformer Level")]
    public static void GenerateLevel()
    {
        EnsureTagExists("Ground");

        GameObject levelRoot = new GameObject("Generated_Platformer_Level");
        Undo.RegisterCreatedObjectUndo(levelRoot, "Generate 2D Platformer Level");

        // 1. 기본 사각형 스프라이트 생성
        Sprite squareSprite = CreateSquareSprite();

        // 2. 시작 바닥 생성
        GameObject startGround = CreateBoxObject("Start_Ground", squareSprite, new Vector3(0f, -2f, 0f), new Vector3(12f, 1f, 1f), new Color(0.3f, 0.3f, 0.35f), levelRoot.transform);
        startGround.tag = "Ground";
        startGround.AddComponent<BoxCollider2D>();

        // 3. 플레이어 생성
        GameObject player = CreateBoxObject("Player", squareSprite, new Vector3(0f, -0.5f, 0f), new Vector3(0.9f, 0.9f, 1f), new Color(0.2f, 0.7f, 1f), levelRoot.transform);
        player.tag = "Player";

        Rigidbody2D playerRb = player.AddComponent<Rigidbody2D>();
        playerRb.bodyType = RigidbodyType2D.Dynamic;
        playerRb.gravityScale = 3f;
        playerRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        playerRb.constraints = RigidbodyConstraints2D.FreezeRotation;

        player.AddComponent<BoxCollider2D>();
        player.AddComponent<PlayerController>();

        // 4. 30개의 계단 중 15개의 장애물이 배치될 계단 인덱스를 무작위 추첨 (첫 계단 제외)
        int totalStairs = 30;
        int totalObstacles = 15;

        List<int> candidateIndices = new List<int>();
        for (int i = 1; i < totalStairs; i++)
        {
            candidateIndices.Add(i);
        }
        // 피셔-예이츠 셔플로 무작위 15개 선택
        for (int i = candidateIndices.Count - 1; i > 0; i--)
        {
            int rnd = Random.Range(0, i + 1);
            int temp = candidateIndices[i];
            candidateIndices[i] = candidateIndices[rnd];
            candidateIndices[rnd] = temp;
        }
        HashSet<int> obstacleStairIndices = new HashSet<int>(candidateIndices.GetRange(0, totalObstacles));

        // 5. 계단, 장애물, 점프 아이템 랜덤 생성 (위로 갈수록 난이도 상승)
        float currentY = 0f;
        float currentX = Random.Range(-3f, 3f);
        int direction = Random.value > 0.5f ? 1 : -1;
        int placedObstacles = 0;
        int placedItems = 0;

        for (int i = 0; i < totalStairs; i++)
        {
            float progress = (float)i / (totalStairs - 1); // 0.0 (하단) ~ 1.0 (최상단)

            // 난이도 기반 범위 내에서 무작위 크기 및 간격 산출
            float baseWidth = Mathf.Lerp(4.6f, 1.7f, progress);
            float platformWidth = Mathf.Clamp(baseWidth + Random.Range(-0.55f, 0.55f), 1.4f, 5.2f);

            float baseHeight = Mathf.Lerp(1.6f, 2.7f, progress);
            float stepHeight = Mathf.Clamp(baseHeight + Random.Range(-0.35f, 0.45f), 1.3f, 3.1f);

            float baseHorizontal = Mathf.Lerp(2.8f, 5.0f, progress);
            float stepHorizontal = Mathf.Clamp(baseHorizontal + Random.Range(-0.9f, 1.1f), 1.8f, 5.8f);

            // 35% 확률로 지그재그 방향을 불규칙하게 전환
            if (Random.value < 0.35f)
            {
                direction *= -1;
            }

            currentY += stepHeight;
            currentX += direction * stepHorizontal;

            // 좌우 경계(-8 ~ 8)를 벗어나면 안쪽으로 반사
            if (currentX > 8f)
            {
                currentX = Random.Range(4.5f, 7.8f);
                direction = -1;
            }
            else if (currentX < -8f)
            {
                currentX = Random.Range(-7.8f, -4.5f);
                direction = 1;
            }

            Vector3 stairPos = new Vector3(currentX, currentY, 0f);
            Vector3 stairScale = new Vector3(platformWidth, 0.5f, 1f);

            // 위로 갈수록 좌우 이동 발판(MoveGound) 등장 확률 증가 (하단 10% -> 최상단 65%)
            float movingPlatformChance = Mathf.Lerp(0.10f, 0.65f, progress);
            bool isMovingPlatform = (i > 1 && Random.value < movingPlatformChance);

            if (isMovingPlatform)
            {
                GameObject movingStair = CreateBoxObject($"Stair_{i + 1:D2}_Moving", squareSprite, stairPos, stairScale, new Color(0.25f, 0.65f, 0.45f), levelRoot.transform);
                movingStair.tag = "Ground";
                movingStair.AddComponent<BoxCollider2D>();

                Rigidbody2D rb = movingStair.AddComponent<Rigidbody2D>();
                rb.bodyType = RigidbodyType2D.Kinematic;

                MoveGound moveGound = movingStair.AddComponent<MoveGound>();
                SerializedObject so = new SerializedObject(moveGound);
                so.FindProperty("moveDistance").floatValue = Random.Range(1.4f, Mathf.Lerp(2.2f, 3.8f, progress));
                so.FindProperty("moveSpeed").floatValue = Random.Range(1.4f, Mathf.Lerp(2.2f, 3.6f, progress));
                so.ApplyModifiedProperties();
            }
            else
            {
                GameObject stair = CreateBoxObject($"Stair_{i + 1:D2}", squareSprite, stairPos, stairScale, new Color(0.45f, 0.45f, 0.5f), levelRoot.transform);
                stair.tag = "Ground";
                stair.AddComponent<BoxCollider2D>();
            }

            // 랜덤 확률로 더블 점프 아이템 배치 (약 20% 확률, 최대 6개)
            if (i > 1 && i < totalStairs - 1 && placedItems < 6 && Random.value < 0.22f)
            {
                placedItems++;
                float randomOffsetX = Random.Range(-platformWidth * 0.4f, platformWidth * 0.4f);
                float randomOffsetY = Random.Range(0.9f, 1.6f);
                Vector3 itemPos = stairPos + new Vector3(randomOffsetX, randomOffsetY, 0f);

                GameObject jumpItemObj = CreateBoxObject($"JumpItem_{placedItems}", squareSprite, itemPos, new Vector3(0.55f, 0.55f, 1f), new Color(0.2f, 0.95f, 0.9f), levelRoot.transform);
                jumpItemObj.transform.rotation = Quaternion.Euler(0f, 0f, 45f);
                BoxCollider2D itemCol = jumpItemObj.AddComponent<BoxCollider2D>();
                itemCol.isTrigger = true;
                jumpItemObj.AddComponent<JumpItem>();
            }

            // 무작위 추첨된 15개 계단에 장애물 생성
            if (obstacleStairIndices.Contains(i))
            {
                placedObstacles++;
                // 위로 갈수록 상하 이동 장애물(MoveDefend) 확률 증가 (하단 15% -> 최상단 85%)
                float movingObstacleChance = Mathf.Lerp(0.15f, 0.85f, progress);
                bool isMovingObstacle = Random.value < movingObstacleChance;

                if (isMovingObstacle)
                {
                    float side = Random.value > 0.5f ? 1f : -1f;
                    float offsetX = side * Random.Range(platformWidth * 0.4f, platformWidth * 0.8f + 1.0f);
                    float offsetY = Random.Range(0.8f, 1.8f);
                    Vector3 obsPos = stairPos + new Vector3(offsetX, offsetY, 0f);

                    GameObject moveDefendObj = CreateBoxObject($"Obstacle_{placedObstacles:D2}_Moving", squareSprite, obsPos, new Vector3(0.75f, 0.75f, 1f), new Color(0.95f, 0.25f, 0.25f), levelRoot.transform);
                    moveDefendObj.AddComponent<BoxCollider2D>();

                    Rigidbody2D obsRb = moveDefendObj.AddComponent<Rigidbody2D>();
                    obsRb.bodyType = RigidbodyType2D.Kinematic;

                    MoveDefend moveDefend = moveDefendObj.AddComponent<MoveDefend>();
                    SerializedObject so = new SerializedObject(moveDefend);
                    so.FindProperty("moveDistance").floatValue = Random.Range(1.2f, Mathf.Lerp(2.0f, 3.2f, progress));
                    so.FindProperty("moveSpeed").floatValue = Random.Range(1.8f, Mathf.Lerp(2.8f, 4.5f, progress));
                    so.FindProperty("bounceForceX").floatValue = Mathf.Lerp(9f, 14f, progress);
                    so.FindProperty("bounceForceY").floatValue = Mathf.Lerp(9f, 13f, progress);
                    so.ApplyModifiedProperties();
                }
                else
                {
                    // 고정 장애물은 발판 위 무작위 위치에 배치
                    float randomX = Random.Range(-platformWidth * 0.38f, platformWidth * 0.38f);
                    Vector3 obsPos = stairPos + new Vector3(randomX, 0.65f, 0f);

                    GameObject defendObj = CreateBoxObject($"Obstacle_{placedObstacles:D2}_Static", squareSprite, obsPos, new Vector3(0.7f, 0.7f, 1f), new Color(0.85f, 0.35f, 0.2f), levelRoot.transform);
                    defendObj.AddComponent<BoxCollider2D>();

                    Defend defend = defendObj.AddComponent<Defend>();
                    SerializedObject so = new SerializedObject(defend);
                    so.FindProperty("bounceForceX").floatValue = Mathf.Lerp(8f, 12f, progress);
                    so.FindProperty("bounceForceY").floatValue = Mathf.Lerp(8f, 12f, progress);
                    so.ApplyModifiedProperties();
                }
            }

            // 6. 마지막(30번째) 계단 위에 도착 깃발 생성
            if (i == totalStairs - 1)
            {
                Vector3 flagPos = stairPos + new Vector3(0f, 1.1f, 0f);
                GameObject flagObj = CreateBoxObject("GoalFlag", squareSprite, flagPos, new Vector3(0.6f, 1.6f, 1f), new Color(1f, 0.85f, 0.1f), levelRoot.transform);
                BoxCollider2D flagCol = flagObj.AddComponent<BoxCollider2D>();
                flagCol.isTrigger = true;
                flagObj.AddComponent<GoalFlag>();
            }
        }

        Selection.activeGameObject = levelRoot;
        Debug.Log($"랜덤 2D 플랫포머 생성 완료! (계단: {totalStairs}개, 장애물: {placedObstacles}개, 점프 아이템: {placedItems}개)");
    }

    private static GameObject CreateBoxObject(string name, Sprite sprite, Vector3 pos, Vector3 scale, Color color, Transform parent)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent);
        obj.transform.position = pos;
        obj.transform.localScale = scale;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;

        return obj;
    }

    private static Sprite CreateSquareSprite()
    {
        Texture2D tex = new Texture2D(16, 16);
        Color[] colors = new Color[16 * 16];
        for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
        tex.SetPixels(colors);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
    }

    private static void EnsureTagExists(string tagName)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == tagName)
                return;
        }

        tagsProp.InsertArrayElementAtIndex(0);
        tagsProp.GetArrayElementAtIndex(0).stringValue = tagName;
        tagManager.ApplyModifiedProperties();
    }
}
