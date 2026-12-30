using UnityEngine;
using UnityEditor;

public class SideViewVFXPrefabBuilderEditor : EditorWindow
{
    private const string PrefabFolderPath = "Assets/GeneratedVFXPrefabs";

    [MenuItem("Tools/Build 2D SideView Combat & Save Prefabs")]
    public static void BuildAllAndSetupScene()
    {
        if (!AssetDatabase.IsValidFolder(PrefabFolderPath))
        {
            AssetDatabase.CreateFolder("Assets", "GeneratedVFXPrefabs");
        }

        Material spriteLitMat = GetSpriteLitDefaultMaterial();

        GameObject pPlayerHit = SaveAsPrefab(CreatePlayerHit(spriteLitMat), "VFX_01_PlayerHit");
        GameObject pEnemyHit = SaveAsPrefab(CreateEnemyHit(spriteLitMat), "VFX_02_EnemyHit");
        GameObject pEnemyDestroy = SaveAsPrefab(CreateEnemyDestroy(spriteLitMat), "VFX_03_EnemyDestroy");
        GameObject pMeleeSlash = SaveAsPrefab(CreateMeleeSlashBlade(spriteLitMat), "VFX_04_MeleeSlash");
        GameObject pMagicProj = SaveAsPrefab(CreateFireballProjectile(spriteLitMat), "VFX_05_FireballProjectile");
        GameObject pAreaExplosion = SaveAsPrefab(CreateAreaExplosion(spriteLitMat), "VFX_06_AreaExplosion");
        GameObject pBuffAura = SaveAsPrefab(CreateBuffAura(spriteLitMat), "VFX_07_BuffAura");
        GameObject pLinearLaser = SaveAsPrefab(CreateLinearLaser(spriteLitMat), "VFX_08_LinearLaser");
        GameObject pShockwaveRing = SaveAsPrefab(CreateShockwaveRing(spriteLitMat), "VFX_09_ShockwaveRing");
        GameObject pWarningCircle = SaveAsPrefab(CreateWarningCircle(spriteLitMat), "VFX_10_WarningCircle");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        SetupSideViewCombatArena(
            spriteLitMat,
            pPlayerHit, pEnemyHit, pEnemyDestroy, pMeleeSlash,
            pMagicProj, pAreaExplosion, pBuffAura, pLinearLaser,
            pShockwaveRing, pWarningCircle
        );

        Debug.Log("All VFX prefabs saved cleanly without Sub-Emitter StopAction warnings.");
    }

    private static GameObject SaveAsPrefab(GameObject tempObj, string prefabName)
    {
        string localPath = $"{PrefabFolderPath}/{prefabName}.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(tempObj, localPath);
        Object.DestroyImmediate(tempObj);
        return prefab;
    }

    private static void SetupSideViewCombatArena(
        Material mat,
        GameObject playerHit, GameObject enemyHit, GameObject enemyDestroy, GameObject meleeSlash,
        GameObject magicProj, GameObject areaExplosion, GameObject buffAura, GameObject linearLaser,
        GameObject shockwaveRing, GameObject warningCircle)
    {
        GameObject arenaRoot = new GameObject("=== 2D_SideView_Combat_Arena ===");
        Undo.RegisterCreatedObjectUndo(arenaRoot, "Setup SideView Combat Arena");

        Sprite squareSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");

        GameObject ground = new GameObject("Ground");
        ground.transform.SetParent(arenaRoot.transform);
        ground.transform.position = new Vector3(0f, -2.5f, 0f);
        ground.transform.localScale = new Vector3(22f, 1f, 1f);
        var gSr = ground.AddComponent<SpriteRenderer>();
        gSr.sprite = squareSprite;
        gSr.material = mat;
        gSr.color = new Color(0.25f, 0.28f, 0.32f, 1f);
        ground.AddComponent<BoxCollider2D>();

        GameObject player = new GameObject("Player_SideView");
        player.transform.SetParent(arenaRoot.transform);
        player.transform.position = new Vector3(-4f, -1.2f, 0f);
        player.transform.localScale = new Vector3(0.9f, 1.4f, 1f);
        var pSr = player.AddComponent<SpriteRenderer>();
        pSr.sprite = squareSprite;
        pSr.material = mat;
        pSr.color = new Color(0.2f, 0.7f, 1f, 1f);
        pSr.sortingOrder = 5;

        var rb = player.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 2.5f;
        player.AddComponent<BoxCollider2D>();

        var combatCtrl = player.AddComponent<SideViewCombatPlayer>();
        combatCtrl.playerHitVfx = playerHit;
        combatCtrl.meleeSlashVfx = meleeSlash;
        combatCtrl.magicProjectileVfx = magicProj;
        combatCtrl.areaExplosionVfx = areaExplosion;
        combatCtrl.buffAuraVfx = buffAura;
        combatCtrl.linearLaserVfx = linearLaser;
        combatCtrl.warningCircleVfx = warningCircle;

        CreateDummyEnemy(arenaRoot.transform, mat, squareSprite, "DummyEnemy_01", new Vector3(2.5f, -1.2f, 0f), enemyHit, enemyDestroy, shockwaveRing);
        CreateDummyEnemy(arenaRoot.transform, mat, squareSprite, "DummyEnemy_02", new Vector3(5.5f, -1.2f, 0f), enemyHit, enemyDestroy, shockwaveRing);

        Selection.activeGameObject = player;
    }

    private static void CreateDummyEnemy(Transform parent, Material mat, Sprite sprite, string name, Vector3 pos, GameObject hitVfx, GameObject destroyVfx, GameObject ringVfx)
    {
        GameObject enemy = new GameObject(name);
        enemy.transform.SetParent(parent);
        enemy.transform.position = pos;
        enemy.transform.localScale = new Vector3(1f, 1.5f, 1f);

        var sr = enemy.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.material = mat;
        sr.color = new Color(0.95f, 0.3f, 0.35f, 1f);
        sr.sortingOrder = 5;

        var col = enemy.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        var enemyScript = enemy.AddComponent<SideViewDummyEnemy>();
        enemyScript.enemyHitVfxPrefab = hitVfx;
        enemyScript.enemyDestroyVfxPrefab = destroyVfx;
        enemyScript.shockwaveRingPrefab = ringVfx;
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
        AssetDatabase.CreateAsset(newMat, $"{PrefabFolderPath}/Sprite-Lit-Default.mat");
        return newMat;
    }

    // 루트 파티클만 StopAction.Destroy를 사용하고, 서브 이미터는 반드시 StopAction.None으로 설정
    private static ParticleSystem CreateBasePS(string name, Transform parent, Material mat, int sortingOrder = 10, bool isSubEmitter = false)
    {
        GameObject go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent, false);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.playOnAwake = !isSubEmitter;
        main.loop = false;
        main.stopAction = isSubEmitter ? ParticleSystemStopAction.None : ParticleSystemStopAction.Destroy;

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

    private static GameObject CreatePlayerHit(Material mat)
    {
        var parent = CreateBasePS("VFX_01_PlayerHit", null, mat, 15, false);
        var main = parent.main;
        main.duration = 0.18f;
        main.startLifetime = 0.14f;
        main.startSpeed = 0f;
        main.startSize = 0.65f;
        main.startColor = new Color(1f, 0.2f, 0.2f, 1f);
        AddBurst(parent, 0f, 1);

        var sol = parent.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.2f, 1f, 1.1f));

        var sub = CreateBasePS("Sub_Shards", parent.transform, mat, 16, true);
        var sMain = sub.main;
        sMain.startLifetime = 0.2f;
        sMain.startSpeed = new ParticleSystem.MinMaxCurve(3.5f, 6f);
        sMain.startSize = 0.1f;
        sMain.startColor = new Color(1f, 0.45f, 0.45f, 1f);
        AddBurst(sub, 0f, 10);

        var shape = sub.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.08f;

        var limitVel = sub.limitVelocityOverLifetime;
        limitVel.enabled = true;
        limitVel.dampen = 0.5f;

        var sRend = sub.GetComponent<ParticleSystemRenderer>();
        sRend.renderMode = ParticleSystemRenderMode.Stretch;
        sRend.velocityScale = 0.08f;
        sRend.lengthScale = 1.6f;

        AddSubEmitter(parent, sub, ParticleSystemSubEmitterType.Birth);
        return parent.gameObject;
    }

    private static GameObject CreateEnemyHit(Material mat)
    {
        var parent = CreateBasePS("VFX_02_EnemyHit", null, mat, 15, false);
        var main = parent.main;
        main.duration = 0.12f;
        main.startLifetime = 0.08f;
        main.startSpeed = 0f;
        main.startSize = 0.55f;
        main.startColor = Color.white;
        AddBurst(parent, 0f, 1);

        var subSpark = CreateBasePS("Sub_Sparks", parent.transform, mat, 16, true);
        var sMain = subSpark.main;
        sMain.startLifetime = 0.18f;
        sMain.startSpeed = new ParticleSystem.MinMaxCurve(4.5f, 7.5f);
        sMain.startSize = 0.08f;
        sMain.gravityModifier = 1.2f;
        sMain.startColor = new Color(1f, 0.85f, 0.3f, 1f);
        AddBurst(subSpark, 0f, 8);

        var shape = subSpark.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 45f;
        shape.radius = 0.04f;

        var sRend = subSpark.GetComponent<ParticleSystemRenderer>();
        sRend.renderMode = ParticleSystemRenderMode.Stretch;
        sRend.lengthScale = 2.0f;

        var subSmoke = CreateBasePS("Sub_Smoke", parent.transform, mat, 14, true);
        var smMain = subSmoke.main;
        smMain.startLifetime = 0.25f;
        smMain.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 1.4f);
        smMain.startSize = 0.28f;
        smMain.startColor = new Color(0.6f, 0.6f, 0.6f, 0.55f);
        AddBurst(subSmoke, 0f, 3);

        AddSubEmitter(parent, subSpark, ParticleSystemSubEmitterType.Birth);
        AddSubEmitter(parent, subSmoke, ParticleSystemSubEmitterType.Birth);
        return parent.gameObject;
    }

    private static GameObject CreateEnemyDestroy(Material mat)
    {
        var parent = CreateBasePS("VFX_03_EnemyDestroy", null, mat, 15, false);
        var main = parent.main;
        main.duration = 0.25f;
        main.startLifetime = 0.14f;
        main.startSpeed = 0f;
        main.startSize = 1.15f;
        main.startColor = new Color(1f, 0.6f, 0.2f, 1f);
        AddBurst(parent, 0f, 1);

        var subOrbs = CreateBasePS("Sub_EnergyOrbs", parent.transform, mat, 16, true);
        var oMain = subOrbs.main;
        oMain.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.5f);
        oMain.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 5.0f);
        oMain.startSize = 0.15f;
        oMain.startColor = new Color(0.4f, 0.9f, 1f, 1f);
        AddBurst(subOrbs, 0f, 16);

        var noise = subOrbs.noise;
        noise.enabled = true;
        noise.strength = 0.8f;
        noise.frequency = 2f;

        var subSmoke = CreateBasePS("Sub_DarkSmoke", parent.transform, mat, 14, true);
        var smMain = subSmoke.main;
        smMain.startLifetime = 0.4f;
        smMain.startSpeed = new ParticleSystem.MinMaxCurve(1.0f, 2.2f);
        smMain.startSize = 0.4f;
        smMain.startColor = new Color(0.2f, 0.2f, 0.2f, 0.75f);
        AddBurst(subSmoke, 0f, 6);

        var sol = subSmoke.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 1.3f));

        AddSubEmitter(parent, subOrbs, ParticleSystemSubEmitterType.Birth);
        AddSubEmitter(parent, subSmoke, ParticleSystemSubEmitterType.Birth);
        return parent.gameObject;
    }

    private static GameObject CreateMeleeSlashBlade(Material mat)
    {
        GameObject bladeRoot = new GameObject("VFX_04_MeleeSlash");

        LineRenderer lr = bladeRoot.AddComponent<LineRenderer>();
        lr.material = mat;
        lr.useWorldSpace = false;
        lr.sortingOrder = 16;
        lr.startColor = new Color(0.5f, 0.92f, 1f, 1f);
        lr.endColor = new Color(0.15f, 0.65f, 1f, 0.85f);

        var bladeScript = bladeRoot.AddComponent<CrescentBladeEffect>();
        bladeScript.arcSegments = 24;
        bladeScript.radius = 0.85f;
        bladeScript.arcAngle = 135f;
        bladeScript.maxBladeThickness = 0.28f;
        bladeScript.duration = 0.16f;
        bladeScript.forwardSlideDistance = 0.4f;
        bladeScript.destroyOnFinish = true;

        var sparkPs = CreateBasePS("Sub_BladeSparks", bladeRoot.transform, mat, 17, false);
        var sMain = sparkPs.main;
        sMain.duration = 0.16f;
        sMain.startLifetime = 0.18f;
        sMain.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 2.8f);
        sMain.startSize = 0.08f;
        sMain.stopAction = ParticleSystemStopAction.None;
        sMain.startColor = new Color(0.85f, 0.98f, 1f, 1f);
        AddBurst(sparkPs, 0f, 12);

        var shape = sparkPs.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.75f;
        shape.arc = 130f;
        shape.rotation = new Vector3(0f, 0f, -65f);

        var sRend = sparkPs.GetComponent<ParticleSystemRenderer>();
        sRend.renderMode = ParticleSystemRenderMode.Stretch;
        sRend.lengthScale = 1.8f;

        return bladeRoot;
    }

    private static GameObject CreateFireballProjectile(Material mat)
    {
        var parent = CreateBasePS("VFX_05_FireballProjectile", null, mat, 16, false);
        var rb = parent.gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        var col = parent.gameObject.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.22f;
        parent.gameObject.AddComponent<SideViewProjectile>();

        var main = parent.main;
        main.loop = true;
        main.duration = 0.5f;
        main.startLifetime = 0.18f;
        main.startSpeed = 0f;
        main.startSize = 0.42f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startColor = new Color(1f, 0.95f, 0.65f, 1f);

        var pEm = parent.emission;
        pEm.rateOverTime = 25f;

        var pSol = parent.sizeOverLifetime;
        pSol.enabled = true;
        pSol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));

        var subFlameTail = CreateBasePS("Sub_FireballTail", parent.transform, mat, 15, true);
        var tMain = subFlameTail.main;
        tMain.startLifetime = 0.26f;
        tMain.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.8f);
        tMain.startSize = 0.36f;
        tMain.simulationSpace = ParticleSystemSimulationSpace.World;
        tMain.startColor = new Color(1f, 0.42f, 0.08f, 0.9f);

        var tEm = subFlameTail.emission;
        tEm.rateOverDistance = 28f;

        var tSol = subFlameTail.sizeOverLifetime;
        tSol.enabled = true;
        tSol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.05f));

        var subEmbers = CreateBasePS("Sub_FireEmbers", parent.transform, mat, 17, true);
        var eMain = subEmbers.main;
        eMain.startLifetime = 0.35f;
        eMain.startSpeed = new ParticleSystem.MinMaxCurve(0.8f, 2.0f);
        eMain.startSize = 0.07f;
        eMain.gravityModifier = -0.3f;
        eMain.simulationSpace = ParticleSystemSimulationSpace.World;
        eMain.startColor = new Color(1f, 0.7f, 0.2f, 1f);

        var eEm = subEmbers.emission;
        eEm.rateOverDistance = 14f;

        var subImpact = CreateBasePS("Sub_FireballImpact", parent.transform, mat, 16, true);
        var iMain = subImpact.main;
        iMain.startLifetime = 0.24f;
        iMain.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 5.5f);
        iMain.startSize = 0.22f;
        iMain.startColor = new Color(1f, 0.45f, 0.1f, 1f);
        AddBurst(subImpact, 0f, 14);

        var iSol = subImpact.sizeOverLifetime;
        iSol.enabled = true;
        iSol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.1f));

        AddSubEmitter(parent, subFlameTail, ParticleSystemSubEmitterType.Birth);
        AddSubEmitter(parent, subEmbers, ParticleSystemSubEmitterType.Birth);
        AddSubEmitter(parent, subImpact, ParticleSystemSubEmitterType.Death);
        return parent.gameObject;
    }

    private static GameObject CreateAreaExplosion(Material mat)
    {
        var parent = CreateBasePS("VFX_06_AreaExplosion", null, mat, 14, false);
        var main = parent.main;
        main.duration = 0.4f;
        main.startLifetime = 0.35f;
        main.startSpeed = 0f;
        main.startSize = 1.4f;
        main.startColor = new Color(1f, 0.3f, 0.1f, 0.85f);
        AddBurst(parent, 0f, 1);

        var sol = parent.sizeOverLifetime;
        sol.enabled = true;
        sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.15f));

        var subFire = CreateBasePS("Sub_MainFire", parent.transform, mat, 16, true);
        var fMain = subFire.main;
        fMain.startLifetime = 0.28f;
        fMain.startSpeed = new ParticleSystem.MinMaxCurve(3.5f, 6.5f);
        fMain.startSize = 0.45f;
        fMain.startColor = new Color(1f, 0.5f, 0.1f, 1f);
        AddBurst(subFire, 0f, 20);

        var subRing = CreateBasePS("Sub_ShockwaveRing", parent.transform, mat, 15, true);
        var rMain = subRing.main;
        rMain.startLifetime = 0.22f;
        rMain.startSpeed = 0f;
        rMain.startSize = 1.8f;
        rMain.startColor = new Color(1f, 0.8f, 0.4f, 0.9f);
        AddBurst(subRing, 0f, 1);

        var rSol = subRing.sizeOverLifetime;
        rSol.enabled = true;
        rSol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.1f, 1f, 1f));

        AddSubEmitter(parent, subFire, ParticleSystemSubEmitterType.Death);
        AddSubEmitter(parent, subRing, ParticleSystemSubEmitterType.Death);
        return parent.gameObject;
    }

    private static GameObject CreateBuffAura(Material mat)
    {
        var parent = CreateBasePS("VFX_07_BuffAura", null, mat, 14, false);
        var main = parent.main;
        main.loop = true;
        main.duration = 1.0f;
        main.startLifetime = 1.0f;
        main.startSpeed = 0f;
        main.startSize = 0.85f;
        main.stopAction = ParticleSystemStopAction.None;
        main.startColor = new Color(0.2f, 1f, 0.5f, 0.7f);

        var pEm = parent.emission;
        pEm.rateOverTime = 2f;

        var rot = parent.rotationOverLifetime;
        rot.enabled = true;
        rot.z = 180f * Mathf.Deg2Rad;

        var subRise = CreateBasePS("Sub_RisingLights", parent.transform, mat, 15, true);
        var rMain = subRise.main;
        rMain.loop = true;
        rMain.startLifetime = 0.65f;
        rMain.startSpeed = 0f;
        rMain.startSize = 0.08f;
        rMain.startColor = new Color(0.6f, 1f, 0.7f, 1f);

        var rEm = subRise.emission;
        rEm.rateOverTime = 16f;

        var shape = subRise.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.45f;

        var vel = subRise.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.Local;
        vel.y = 2.0f;

        var trails = subRise.trails;
        trails.enabled = true;
        trails.lifetime = 0.18f;

        var rRend = subRise.GetComponent<ParticleSystemRenderer>();
        rRend.trailMaterial = mat;

        AddSubEmitter(parent, subRise, ParticleSystemSubEmitterType.Birth);
        return parent.gameObject;
    }

    private static GameObject CreateLinearLaser(Material mat)
    {
        GameObject go = new GameObject("VFX_08_LinearLaser");
        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.material = mat;
        lr.useWorldSpace = false;
        lr.sortingOrder = 16;
        lr.startColor = new Color(0.2f, 0.9f, 1f, 1f);
        lr.endColor = new Color(0.8f, 1f, 1f, 1f);

        var comp = go.AddComponent<LinearLineEffect>();
        comp.segments = 12;
        comp.jitterAmount = 0.08f;
        comp.startWidth = 0.18f;
        comp.duration = 0.2f;
        comp.destroyOnFinish = true;
        return go;
    }

    private static GameObject CreateShockwaveRing(Material mat)
    {
        GameObject go = new GameObject("VFX_09_ShockwaveRing");
        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.material = mat;
        lr.useWorldSpace = false;
        lr.loop = true;
        lr.sortingOrder = 16;
        lr.startColor = new Color(1f, 0.75f, 0.25f, 1f);
        lr.endColor = new Color(1f, 0.75f, 0.25f, 1f);

        var comp = go.AddComponent<CircularLoopEffect>();
        comp.circleSegments = 36;
        comp.startRadius = 0.15f;
        comp.endRadius = 0.95f;
        comp.startWidth = 0.15f;
        comp.endWidth = 0f;
        comp.duration = 0.22f;
        comp.destroyOnFinish = true;
        return go;
    }

    private static GameObject CreateWarningCircle(Material mat)
    {
        GameObject go = new GameObject("VFX_10_WarningCircle");
        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.material = mat;
        lr.useWorldSpace = false;
        lr.loop = true;
        lr.sortingOrder = 14;
        lr.startColor = new Color(1f, 0.2f, 0.15f, 0.9f);
        lr.endColor = new Color(1f, 0.2f, 0.15f, 0.9f);

        var comp = go.AddComponent<CircularLoopEffect>();
        comp.circleSegments = 44;
        comp.startRadius = 1.35f;
        comp.endRadius = 0.1f;
        comp.startWidth = 0.06f;
        comp.endWidth = 0.16f;
        comp.duration = 0.35f;
        comp.destroyOnFinish = true;
        return go;
    }
}
