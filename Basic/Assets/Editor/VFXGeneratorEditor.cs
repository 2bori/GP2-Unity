using UnityEngine;
using UnityEditor;

public class VFXGeneratorEditor : EditorWindow
{
    [MenuItem("Tools/Generate 2D Skill VFX")]
    public static void GenerateAllVFX()
    {
        // URP 2D 환경의 Sprite-Lit-Default 머티리얼 로드 및 생성
        Material spriteLitMat = GetSpriteLitDefaultMaterial();

        GameObject root = new GameObject("=== 2D_Skill_VFX_Collection ===");
        Undo.RegisterCreatedObjectUndo(root, "Create 2D Skill VFX");

        CreatePlayerHit(root.transform, spriteLitMat);
        CreateEnemyHit(root.transform, spriteLitMat);
        CreateEnemyDestroy(root.transform, spriteLitMat);
        CreateMeleeSlash(root.transform, spriteLitMat);
        CreateMagicProjectile(root.transform, spriteLitMat);
        CreateAreaExplosion(root.transform, spriteLitMat);
        CreateBuffAura(root.transform, spriteLitMat);

        Selection.activeGameObject = root;
        Debug.Log("✅ Sprite-Lit-Default 머티리얼이 적용된 7종의 2D 파티클 스킬 이펙트가 씬에 생성되었습니다!");
    }

    private static Material GetSpriteLitDefaultMaterial()
    {
        // 프로젝트 내 기본 Sprite-Lit-Default 머티리얼 탐색
        string[] guids = AssetDatabase.FindAssets("Sprite-Lit-Default t:Material");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material foundMat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (foundMat != null && foundMat.name == "Sprite-Lit-Default")
            {
                return foundMat;
            }
        }

        // 찾지 못할 경우 셰이더로 직접 생성
        Shader litShader = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default");
        if (litShader == null)
        {
            litShader = Shader.Find("Sprites/Default");
            Debug.LogWarning("Universal Render Pipeline/2D/Sprite-Lit-Default 셰이더를 찾을 수 없어 Sprites/Default로 대체합니다.");
        }

        Material newMat = new Material(litShader);
        newMat.name = "Sprite-Lit-Default";
        return newMat;
    }

    // 공통 파티클 기본 세팅 헬퍼
    private static ParticleSystem CreateBasePS(string name, Transform parent, Material mat, int sortingOrder = 10)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.playOnAwake = true;
        main.loop = false;
        main.stopAction = ParticleSystemStopAction.None; // 씬 테스트용 (프리팹화 시 Destroy 권장)

        var emission = ps.emission;
        emission.rateOverTime = 0;

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.material = mat;
        renderer.sortingOrder = sortingOrder;

        return ps;
    }

    private static void AddBurst(ParticleSystem ps, float time, short count)
    {
        var emission = ps.emission;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(time, count) });
    }

    private static void AddSubEmitter(ParticleSystem parent, ParticleSystem sub, ParticleSystemSubEmitterType type)
    {
        var subModule = parent.subEmitters;
        subModule.enabled = true;
        subModule.AddSubEmitter(sub, type, ParticleSystemSubEmitterProperties.InheritNothing);
    }

    // 1. 플레이어 피격
    private static void CreatePlayerHit(Transform root, Material mat)
    {
        var parent = CreateBasePS("01_PlayerHit", root, mat, 15);
        parent.transform.position = new Vector3(-6, 2, 0);
        var main = parent.main;
        main.duration = 0.2f;
        main.startLifetime = 0.15f;
        main.startSpeed = 0f;
        main.startSize = 1.5f;
        main.startColor = new Color(1f, 0.2f, 0.2f, 1f);
        AddBurst(parent, 0f, 1);

        var sol = parent.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.2f, 1f, 1.5f));

        // Sub: 날카로운 파편
        var sub = CreateBasePS("Sub_Shards", parent.transform, mat, 16);
        var sMain = sub.main;
        sMain.startLifetime = 0.25f;
        sMain.startSpeed = new ParticleSystem.MinMaxCurve(8f, 12f);
        sMain.startSize = 0.2f;
        sMain.startColor = new Color(1f, 0.4f, 0.4f, 1f);
        AddBurst(sub, 0f, 12);

        var shape = sub.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.1f;

        var limitVel = sub.limitVelocityOverLifetime;
        limitVel.enabled = true;
        limitVel.dampen = 0.5f;

        var sRend = sub.GetComponent<ParticleSystemRenderer>();
        sRend.renderMode = ParticleSystemRenderMode.Stretch;
        sRend.velocityScale = 0.1f;
        sRend.lengthScale = 2f;

        AddSubEmitter(parent, sub, ParticleSystemSubEmitterType.Birth);
    }

    // 2. 적 피격
    private static void CreateEnemyHit(Transform root, Material mat)
    {
        var parent = CreateBasePS("02_EnemyHit", root, mat, 15);
        parent.transform.position = new Vector3(-3, 2, 0);
        var main = parent.main;
        main.duration = 0.15f;
        main.startLifetime = 0.08f;
        main.startSpeed = 0f;
        main.startSize = 1.2f;
        main.startColor = Color.white;
        AddBurst(parent, 0f, 1);

        // Sub 1: 방향성 스파크
        var subSpark = CreateBasePS("Sub_Sparks", parent.transform, mat, 16);
        var sMain = subSpark.main;
        sMain.startLifetime = 0.2f;
        sMain.startSpeed = new ParticleSystem.MinMaxCurve(10f, 15f);
        sMain.startSize = 0.15f;
        sMain.gravityModifier = 1.5f;
        sMain.startColor = new Color(1f, 0.85f, 0.3f, 1f);
        AddBurst(subSpark, 0f, 10);

        var shape = subSpark.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 45f;
        shape.radius = 0.05f;

        var sRend = subSpark.GetComponent<ParticleSystemRenderer>();
        sRend.renderMode = ParticleSystemRenderMode.Stretch;
        sRend.lengthScale = 3f;

        // Sub 2: 잔상 연기
        var subSmoke = CreateBasePS("Sub_Smoke", parent.transform, mat, 14);
        var smMain = subSmoke.main;
        smMain.startLifetime = 0.3f;
        smMain.startSpeed = new ParticleSystem.MinMaxCurve(1f, 2f);
        smMain.startSize = 0.5f;
        smMain.startColor = new Color(0.6f, 0.6f, 0.6f, 0.6f);
        AddBurst(subSmoke, 0f, 4);

        AddSubEmitter(parent, subSpark, ParticleSystemSubEmitterType.Birth);
        AddSubEmitter(parent, subSmoke, ParticleSystemSubEmitterType.Birth);
    }

    // 3. 적 파괴
    private static void CreateEnemyDestroy(Transform root, Material mat)
    {
        var parent = CreateBasePS("03_EnemyDestroy", root, mat, 15);
        parent.transform.position = new Vector3(0, 2, 0);
        var main = parent.main;
        main.duration = 0.3f;
        main.startLifetime = 0.15f;
        main.startSpeed = 0f;
        main.startSize = 2.5f;
        main.startColor = new Color(1f, 0.6f, 0.2f, 1f);
        AddBurst(parent, 0f, 1);

        // Sub 1: 영혼/에너지 조각
        var subOrbs = CreateBasePS("Sub_EnergyOrbs", parent.transform, mat, 16);
        var oMain = subOrbs.main;
        oMain.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.6f);
        oMain.startSpeed = new ParticleSystem.MinMaxCurve(5f, 9f);
        oMain.startSize = 0.3f;
        oMain.startColor = new Color(0.4f, 0.9f, 1f, 1f);
        AddBurst(subOrbs, 0f, 20);

        var noise = subOrbs.noise;
        noise.enabled = true;
        noise.strength = 1.5f;
        noise.frequency = 2f;

        // Sub 2: 검은 연기
        var subSmoke = CreateBasePS("Sub_DarkSmoke", parent.transform, mat, 14);
        var smMain = subSmoke.main;
        smMain.startLifetime = 0.5f;
        smMain.startSpeed = new ParticleSystem.MinMaxCurve(2f, 4f);
        smMain.startSize = 0.8f;
        smMain.startColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
        AddBurst(subSmoke, 0f, 8);

        var sol = subSmoke.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.8f, 1f, 1.8f));

        AddSubEmitter(parent, subOrbs, ParticleSystemSubEmitterType.Birth);
        AddSubEmitter(parent, subSmoke, ParticleSystemSubEmitterType.Birth);
    }

    // 4. 근접 검기
    private static void CreateMeleeSlash(Transform root, Material mat)
    {
        var parent = CreateBasePS("04_MeleeSlash", root, mat, 15);
        parent.transform.position = new Vector3(3, 2, 0);
        var main = parent.main;
        main.duration = 0.2f;
        main.startLifetime = 0.18f;
        main.startSpeed = 0f;
        main.startSize = 2.5f;
        main.startColor = new Color(0.3f, 0.8f, 1f, 1f);
        AddBurst(parent, 0f, 1);

        // Sub: 궤적 스파크
        var sub = CreateBasePS("Sub_SlashParticles", parent.transform, mat, 16);
        var sMain = sub.main;
        sMain.startLifetime = 0.25f;
        sMain.startSpeed = new ParticleSystem.MinMaxCurve(1f, 3f);
        sMain.startSize = 0.15f;
        sMain.startColor = Color.white;
        AddBurst(sub, 0f, 15);

        var shape = sub.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 1.2f;
        shape.arc = 120f;

        AddSubEmitter(parent, sub, ParticleSystemSubEmitterType.Birth);
    }

    // 5. 마법 투사체
    private static void CreateMagicProjectile(Transform root, Material mat)
    {
        var parent = CreateBasePS("05_MagicProjectile", root, mat, 15);
        parent.transform.position = new Vector3(-4.5f, -2, 0);

        // 2D 물리 및 충돌 컴포넌트 추가
        var rb = parent.gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        var col = parent.gameObject.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.3f;

        var main = parent.main;
        main.loop = true;
        main.duration = 1.0f;
        main.startLifetime = 0.5f;
        main.startSpeed = 0f;
        main.startSize = 0.8f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startColor = new Color(0.7f, 0.3f, 1f, 1f);

        var pEm = parent.emission;
        pEm.rateOverTime = 10f;

        // Sub 1: 꼬리 잔상
        var subTrail = CreateBasePS("Sub_MagicTrail", parent.transform, mat, 14);
        var tMain = subTrail.main;
        tMain.startLifetime = 0.3f;
        tMain.startSpeed = 0.5f;
        tMain.startSize = 0.4f;
        tMain.simulationSpace = ParticleSystemSimulationSpace.World;
        tMain.startColor = new Color(0.5f, 0.2f, 0.9f, 0.8f);

        var tEm = subTrail.emission;
        tEm.rateOverDistance = 15f;

        // Sub 2: 착탄 폭발 (Death 시 발동)
        var subImpact = CreateBasePS("Sub_ImpactBurst", parent.transform, mat, 16);
        var iMain = subImpact.main;
        iMain.startLifetime = 0.25f;
        iMain.startSpeed = 6f;
        iMain.startSize = 0.25f;
        iMain.startColor = new Color(0.9f, 0.6f, 1f, 1f);
        AddBurst(subImpact, 0f, 15);

        AddSubEmitter(parent, subTrail, ParticleSystemSubEmitterType.Birth);
        AddSubEmitter(parent, subImpact, ParticleSystemSubEmitterType.Death);
    }

    // 6. 폭발 범위기
    private static void CreateAreaExplosion(Transform root, Material mat)
    {
        var parent = CreateBasePS("06_AreaExplosion", root, mat, 14);
        parent.transform.position = new Vector3(-1.5f, -2, 0);
        var main = parent.main;
        main.duration = 0.5f;
        main.startLifetime = 0.4f;
        main.startSpeed = 0f;
        main.startSize = 3.0f;
        main.startColor = new Color(1f, 0.3f, 0.1f, 0.8f);
        AddBurst(parent, 0f, 1);

        var sol = parent.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.15f)); // 안쪽으로 수축

        // Sub 1: 메인 화염 폭발 (Death 시)
        var subFire = CreateBasePS("Sub_MainFire", parent.transform, mat, 16);
        var fMain = subFire.main;
        fMain.startLifetime = 0.35f;
        fMain.startSpeed = new ParticleSystem.MinMaxCurve(8f, 14f);
        fMain.startSize = 1.0f;
        fMain.startColor = new Color(1f, 0.5f, 0.1f, 1f);
        AddBurst(subFire, 0f, 30);

        // Sub 2: 충격파 링 (Death 시)
        var subRing = CreateBasePS("Sub_ShockwaveRing", parent.transform, mat, 15);
        var rMain = subRing.main;
        rMain.startLifetime = 0.25f;
        rMain.startSpeed = 0f;
        rMain.startSize = 4.0f;
        rMain.startColor = new Color(1f, 0.8f, 0.4f, 0.9f);
        AddBurst(subRing, 0f, 1);

        var rSol = subRing.sizeOverLifetime;
        rSol.enabled = true;
        rSol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.1f, 1f, 1f));

        AddSubEmitter(parent, subFire, ParticleSystemSubEmitterType.Death);
        AddSubEmitter(parent, subRing, ParticleSystemSubEmitterType.Death);
    }

    // 7. 버프 오라
    private static void CreateBuffAura(Transform root, Material mat)
    {
        var parent = CreateBasePS("07_BuffAura", root, mat, 14);
        parent.transform.position = new Vector3(1.5f, -2, 0);
        var main = parent.main;
        main.loop = true;
        main.duration = 1.0f;
        main.startLifetime = 1.0f;
        main.startSpeed = 0f;
        main.startSize = 1.5f;
        main.startColor = new Color(0.2f, 1f, 0.5f, 0.7f);

        var pEm = parent.emission;
        pEm.rateOverTime = 2f;

        var rot = parent.rotationOverLifetime;
        rot.enabled = true;
        rot.z = 180f * Mathf.Deg2Rad;

        // Sub: 상승하는 빛 입자 + 트레일
        var subRise = CreateBasePS("Sub_RisingLights", parent.transform, mat, 15);
        var rMain = subRise.main;
        rMain.loop = true;
        rMain.startLifetime = 0.8f;
        rMain.startSpeed = 0f;
        rMain.startSize = 0.15f;
        rMain.startColor = new Color(0.6f, 1f, 0.7f, 1f);

        var rEm = subRise.emission;
        rEm.rateOverTime = 20f;

        var shape = subRise.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.7f;

        var vel = subRise.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.Local;
        vel.y = 3.5f; // 2D 화면 위쪽으로 상승

        var trails = subRise.trails;
        trails.enabled = true;
        trails.lifetime = 0.2f;

        var rRend = subRise.GetComponent<ParticleSystemRenderer>();
        rRend.trailMaterial = mat;

        AddSubEmitter(parent, subRise, ParticleSystemSubEmitterType.Birth);
    }
}
