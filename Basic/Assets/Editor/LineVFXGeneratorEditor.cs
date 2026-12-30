using UnityEngine;
using UnityEditor;

public class LineVFXGeneratorEditor : EditorWindow
{
    [MenuItem("Tools/Generate 2D LineRenderer VFX")]
    public static void GenerateLineVFX()
    {
        Material spriteLitMat = GetSpriteLitDefaultMaterial();

        GameObject root = new GameObject("=== 2D_LineRenderer_VFX ===");
        Undo.RegisterCreatedObjectUndo(root, "Create 2D LineRenderer VFX");

        // 1. 직선 레이저 이펙트
        GameObject laserGo = CreateBaseLineObject("01_Linear_Laser", root.transform, spriteLitMat, new Vector3(-4f, 1.5f, 0f));
        var laserComp = laserGo.AddComponent<LinearLineEffect>();
        laserComp.startPoint = Vector2.zero;
        laserComp.endPoint = new Vector2(4f, 0f);
        laserComp.segments = 2;
        laserComp.jitterAmount = 0f;
        laserComp.startWidth = 0.45f;
        laserComp.duration = 0.25f;
        laserComp.destroyOnFinish = false; // 씬 테스트용

        var laserLr = laserGo.GetComponent<LineRenderer>();
        laserLr.startColor = new Color(0.2f, 0.9f, 1f, 1f);
        laserLr.endColor = new Color(0.8f, 1f, 1f, 1f);
        laserLr.positionCount = 2;
        laserLr.SetPosition(0, Vector3.zero);
        laserLr.SetPosition(1, new Vector3(4f, 0f, 0f));

        // 2. 전격(번개) 선형 이펙트
        GameObject lightningGo = CreateBaseLineObject("02_Linear_Lightning", root.transform, spriteLitMat, new Vector3(-4f, -1.5f, 0f));
        var lightningComp = lightningGo.AddComponent<LinearLineEffect>();
        lightningComp.startPoint = Vector2.zero;
        lightningComp.endPoint = new Vector2(4f, 0f);
        lightningComp.segments = 14;
        lightningComp.jitterAmount = 0.3f;
        lightningComp.startWidth = 0.3f;
        lightningComp.duration = 0.3f;
        lightningComp.destroyOnFinish = false;

        var lightningLr = lightningGo.GetComponent<LineRenderer>();
        lightningLr.startColor = new Color(1f, 0.9f, 0.2f, 1f);
        lightningLr.endColor = new Color(1f, 0.5f, 0.1f, 1f);
        lightningLr.positionCount = 2;
        lightningLr.SetPosition(0, Vector3.zero);
        lightningLr.SetPosition(1, new Vector3(4f, 0f, 0f));

        // 3. 원형 충격파 링 (Loop = true)
        GameObject shockwaveGo = CreateBaseLineObject("03_CircularLoop_Shockwave", root.transform, spriteLitMat, new Vector3(2.5f, 1.5f, 0f));
        var shockwaveComp = shockwaveGo.AddComponent<CircularLoopEffect>();
        shockwaveComp.circleSegments = 48;
        shockwaveComp.startRadius = 0.2f;
        shockwaveComp.endRadius = 2.2f;
        shockwaveComp.startWidth = 0.35f;
        shockwaveComp.endWidth = 0f;
        shockwaveComp.duration = 0.35f;
        shockwaveComp.destroyOnFinish = false;

        var shockwaveLr = shockwaveGo.GetComponent<LineRenderer>();
        shockwaveLr.loop = true;
        shockwaveLr.startColor = new Color(1f, 0.4f, 0.2f, 1f);
        shockwaveLr.endColor = new Color(1f, 0.4f, 0.2f, 1f);
        DrawPreviewCircle(shockwaveLr, 48, 1.2f);

        // 4. 원형 수축 경고 장판 (Loop = true)
        GameObject warningGo = CreateBaseLineObject("04_CircularLoop_ShrinkWarning", root.transform, spriteLitMat, new Vector3(2.5f, -1.5f, 0f));
        var warningComp = warningGo.AddComponent<CircularLoopEffect>();
        warningComp.circleSegments = 48;
        warningComp.startRadius = 2.2f;
        warningComp.endRadius = 0.1f;
        warningComp.startWidth = 0.08f;
        warningComp.endWidth = 0.3f;
        warningComp.duration = 0.5f;
        warningComp.destroyOnFinish = false;

        var warningLr = warningGo.GetComponent<LineRenderer>();
        warningLr.loop = true;
        warningLr.startColor = new Color(1f, 0.15f, 0.15f, 0.9f);
        warningLr.endColor = new Color(1f, 0.15f, 0.15f, 0.9f);
        DrawPreviewCircle(warningLr, 48, 2.2f);

        Selection.activeGameObject = root;
        Debug.Log("✅ Sprite-Lit-Default 머티리얼이 적용된 4종의 LineRenderer 이펙트가 씬에 생성되었습니다!");
    }

    private static GameObject CreateBaseLineObject(string name, Transform parent, Material mat, Vector3 localPos)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;

        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.material = mat;
        lr.useWorldSpace = false;
        lr.sortingOrder = 15;
        lr.widthMultiplier = 0.3f;
        return go;
    }

    private static void DrawPreviewCircle(LineRenderer lr, int segments, float radius)
    {
        lr.positionCount = segments;
        float step = 360f / segments;
        for (int i = 0; i < segments; i++)
        {
            float rad = Mathf.Deg2Rad * (i * step);
            lr.SetPosition(i, new Vector3(Mathf.Cos(rad) * radius, Mathf.Sin(rad) * radius, 0f));
        }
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
