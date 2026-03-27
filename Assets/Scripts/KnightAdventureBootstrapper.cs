using System.Collections.Generic;
using UnityEngine;

public static class KnightAdventureBootstrapper
{
    private const string GeneratedRootName = "GeneratedLevel";

    public static void EnsureScene(PlayerController player)
    {
        if (player == null)
        {
            return;
        }

        KnightGameManager gameManager = Object.FindAnyObjectByType<KnightGameManager>();
        if (gameManager == null)
        {
            GameObject managerObject = new GameObject("KnightGameManager");
            gameManager = managerObject.AddComponent<KnightGameManager>();
        }

        Health playerHealth = player.GetComponent<Health>();
        if (playerHealth == null)
        {
            playerHealth = player.gameObject.AddComponent<Health>();
            playerHealth.Configure(5, false);
        }

        gameManager.RegisterPlayer(player, playerHealth);
        ProceduralAudioManager.EnsureExists();
        EnsureCamera(player.transform);
        EnsurePlayerPresentation(player.gameObject);
        EnsureBackground(player.transform);

        if (GameObject.Find(GeneratedRootName) == null)
        {
            CreateGeneratedLevel();
        }

        EnsureHudCanvas(gameManager);
    }

    private static void EnsureCamera(Transform playerTarget)
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            return;
        }

        SimpleCameraFollow follow = mainCamera.GetComponent<SimpleCameraFollow>();
        if (follow == null)
        {
            follow = mainCamera.gameObject.AddComponent<SimpleCameraFollow>();
        }

        follow.SetTarget(playerTarget);
    }

    private static void EnsureHudCanvas(KnightGameManager gameManager)
    {
        if (gameManager == null || Object.FindAnyObjectByType<KnightHudCanvas>() != null)
        {
            return;
        }

        GameObject hudObject = new GameObject("KnightHudCanvas", typeof(RectTransform));
        KnightHudCanvas hudCanvas = hudObject.AddComponent<KnightHudCanvas>();
        hudCanvas.Setup(gameManager);
    }

    private static void EnsureBackground(Transform playerTarget)
    {
        if (GameObject.Find("GeneratedBackground") != null)
        {
            return;
        }

        GameObject backgroundRoot = new GameObject("GeneratedBackground");

        CreateBackdropPanel(backgroundRoot.transform, "Sky", ProceduralSpriteLibrary.GetSkySprite(), new Vector3(18f, 4f, 15f), new Vector2(54f, 28f), Color.white, -60);
        CreateBackdropPanel(backgroundRoot.transform, "Moon", ProceduralSpriteLibrary.GetMoonSprite(), new Vector3(29f, 7.5f, 14f), new Vector2(3.2f, 3.2f), new Color(1f, 0.96f, 0.86f, 0.95f), -57, playerTarget, new Vector2(0.03f, 0f));
        CreateNightSkyDetails(backgroundRoot.transform, playerTarget);

        CreateParallaxDecor(backgroundRoot.transform, "Cloud_A", ProceduralSpriteLibrary.GetCloudSprite(), new Vector3(8f, 6.5f, 13f), new Vector2(5f, 2.1f), new Color(1f, 1f, 1f, 0.68f), -56, playerTarget, new Vector2(0.08f, 0f));
        CreateParallaxDecor(backgroundRoot.transform, "Cloud_B", ProceduralSpriteLibrary.GetCloudSprite(), new Vector3(20f, 5.7f, 13f), new Vector2(4.5f, 1.8f), new Color(0.92f, 0.97f, 1f, 0.5f), -56, playerTarget, new Vector2(0.06f, 0f));
        CreateParallaxDecor(backgroundRoot.transform, "Cloud_C", ProceduralSpriteLibrary.GetCloudSprite(), new Vector3(33f, 6.8f, 13f), new Vector2(5.6f, 2.3f), new Color(0.96f, 0.98f, 1f, 0.58f), -56, playerTarget, new Vector2(0.07f, 0f));

        CreateParallaxDecor(backgroundRoot.transform, "Mountain_Far_A", ProceduralSpriteLibrary.GetMountainSprite(new Color(0.16f, 0.22f, 0.38f)), new Vector3(6f, 0.2f, 12f), new Vector2(13f, 7f), Color.white, -52, playerTarget, new Vector2(0.12f, 0f));
        CreateParallaxDecor(backgroundRoot.transform, "Mountain_Far_B", ProceduralSpriteLibrary.GetMountainSprite(new Color(0.2f, 0.25f, 0.42f)), new Vector3(20f, 0.4f, 12f), new Vector2(14f, 7.5f), Color.white, -52, playerTarget, new Vector2(0.12f, 0f));
        CreateParallaxDecor(backgroundRoot.transform, "Mountain_Far_C", ProceduralSpriteLibrary.GetMountainSprite(new Color(0.18f, 0.22f, 0.36f)), new Vector3(34f, 0.3f, 12f), new Vector2(13f, 7.2f), Color.white, -52, playerTarget, new Vector2(0.12f, 0f));

        CreateParallaxDecor(backgroundRoot.transform, "Temple_A", ProceduralSpriteLibrary.GetTempleSprite(new Color(0.1f, 0.14f, 0.2f)), new Vector3(10f, -0.15f, 11f), new Vector2(7f, 3.6f), new Color(1f, 1f, 1f, 0.95f), -48, playerTarget, new Vector2(0.2f, 0f));
        CreateParallaxDecor(backgroundRoot.transform, "Temple_B", ProceduralSpriteLibrary.GetTempleSprite(new Color(0.14f, 0.18f, 0.25f)), new Vector3(27f, -0.25f, 11f), new Vector2(8.2f, 4f), new Color(1f, 1f, 1f, 0.92f), -48, playerTarget, new Vector2(0.18f, 0f));

        CreateBackdropPanel(backgroundRoot.transform, "Mist_Band", ProceduralSpriteLibrary.GetCloudSprite(), new Vector3(18f, -0.7f, 10f), new Vector2(52f, 4f), new Color(0.74f, 0.84f, 0.96f, 0.16f), -44, playerTarget, new Vector2(0.28f, 0f));
        CreateForegroundProps(backgroundRoot.transform, playerTarget);
    }

    private static void CreateGeneratedLevel()
    {
        GameObject root = new GameObject(GeneratedRootName);

        CreatePlatform(root.transform, "Ground_1", new Vector3(6f, -3f, 0f), new Vector3(10f, 1f, 1f), new Color(0.33f, 0.5f, 0.29f));
        CreatePlatform(root.transform, "Ground_2", new Vector3(18f, -3f, 0f), new Vector3(9f, 1f, 1f), new Color(0.32f, 0.46f, 0.27f));
        CreatePlatform(root.transform, "Ground_3", new Vector3(30f, -3f, 0f), new Vector3(10f, 1f, 1f), new Color(0.34f, 0.48f, 0.28f));
        CreatePlatform(root.transform, "Upper_1", new Vector3(10f, 0.2f, 0f), new Vector3(3f, 0.45f, 1f), new Color(0.39f, 0.46f, 0.31f));
        CreatePlatform(root.transform, "Upper_2", new Vector3(21f, 0.9f, 0f), new Vector3(3f, 0.45f, 1f), new Color(0.37f, 0.44f, 0.3f));
        CreatePlatform(root.transform, "Upper_3", new Vector3(32f, 1.6f, 0f), new Vector3(3.5f, 0.45f, 1f), new Color(0.37f, 0.45f, 0.3f));
        CreateMovingPlatform(root.transform, "MovingPlatform", new Vector3(25f, -1f, 0f), new Vector3(28.5f, 0.8f, 0f), new Vector3(2.7f, 0.45f, 1f), new Color(0.27f, 0.56f, 0.65f));

        CreateSpike(root.transform, "SpikePit_A", new Vector3(13.8f, -2.5f, 0f), new Vector3(2.6f, 0.35f, 1f));
        CreateSpike(root.transform, "SpikePit_B", new Vector3(24.4f, -2.5f, 0f), new Vector3(2.2f, 0.35f, 1f));

        CreateCheckpoint(root.transform, "Checkpoint_A", new Vector3(4.5f, -1.8f, 0f));
        CreateCheckpoint(root.transform, "Checkpoint_B", new Vector3(17f, -1.8f, 0f));
        CreateCheckpoint(root.transform, "Checkpoint_C", new Vector3(29f, -1.8f, 0f));
        CreateGoalPortal(root.transform, "GoalPortal", new Vector3(35.5f, -1.55f, 0f));

        ArenaGate gateA = CreateGate(root.transform, "Gate_A", new Vector3(14.6f, -1.45f, 0f), new Vector3(0.6f, 3.1f, 1f));
        ArenaGate gateB = CreateGate(root.transform, "Gate_B", new Vector3(26.6f, -1.45f, 0f), new Vector3(0.6f, 3.1f, 1f));
        ArenaGate gateC = CreateGate(root.transform, "Gate_C", new Vector3(34.2f, -1.45f, 0f), new Vector3(0.6f, 3.1f, 1f));

        EnemyPatrol zone1EnemyA = CreateEnemy(root.transform, "Bandit_A", new Vector3(8.5f, -2.1f, 0f), 2f, new Color(0.84f, 0.24f, 0.24f));
        EnemyPatrol zone1EnemyB = CreateEnemy(root.transform, "Bandit_B", new Vector3(11f, -2.1f, 0f), 1.5f, new Color(0.83f, 0.38f, 0.19f));
        EnemyPatrol zone2EnemyA = CreateEnemy(root.transform, "Ninja_A", new Vector3(19.5f, -2.1f, 0f), 2f, new Color(0.76f, 0.2f, 0.56f));
        EnemyPatrol zone2EnemyB = CreateEnemy(root.transform, "Ninja_B", new Vector3(22f, -2.1f, 0f), 1.8f, new Color(0.69f, 0.25f, 0.72f));
        EnemyPatrol zone2EnemyC = CreateEnemy(root.transform, "Ninja_C", new Vector3(21f, -0.2f, 0f), 1.2f, new Color(0.88f, 0.44f, 0.18f));
        EnemyPatrol zone3EnemyA = CreateEnemy(root.transform, "BossGuard_A", new Vector3(30.3f, -2.1f, 0f), 1.8f, new Color(0.18f, 0.63f, 0.83f));
        EnemyPatrol zone3EnemyB = CreateBossEnemy(root.transform, "KuroBoss", new Vector3(32.8f, -1.8f, 0f), 2.2f, new Color(0.14f, 0.16f, 0.18f), new Color(0.92f, 0.24f, 0.2f));

        CreateEncounter(root.transform, "Encounter_A", new Vector3(10.3f, -1.3f, 0f), new Vector3(6f, 4f, 1f), "1", 1, gateA, zone1EnemyA, zone1EnemyB);
        CreateEncounter(root.transform, "Encounter_B", new Vector3(21.1f, -1.1f, 0f), new Vector3(7f, 4.5f, 1f), "2", 1, gateB, zone2EnemyA, zone2EnemyB, zone2EnemyC);
        CreateEncounter(root.transform, "Encounter_C", new Vector3(31.7f, -1.1f, 0f), new Vector3(6.5f, 4.5f, 1f), "Boss", 2, gateC, zone3EnemyA, zone3EnemyB);

        CreateCoin(root.transform, "Coin_A", new Vector3(6.8f, -1.4f, 0f));
        CreateCoin(root.transform, "Coin_B", new Vector3(10f, 1.2f, 0f));
        CreateCoin(root.transform, "Coin_C", new Vector3(12.2f, -1.4f, 0f));
        CreateCoin(root.transform, "Coin_D", new Vector3(18f, -1.4f, 0f));
        CreateCoin(root.transform, "Coin_E", new Vector3(21f, 1.9f, 0f));
        CreateCoin(root.transform, "Coin_F", new Vector3(23.5f, -1.4f, 0f));
        CreateCoin(root.transform, "Coin_G", new Vector3(28.5f, -0.1f, 0f));
        CreateCoin(root.transform, "Coin_H", new Vector3(31.8f, 2.7f, 0f));
        CreateCoin(root.transform, "Coin_I", new Vector3(35.4f, -0.6f, 0f));
    }

    private static void CreatePlatform(Transform parent, string objectName, Vector3 position, Vector3 scale, Color color)
    {
        GameObject platform = new GameObject(objectName);
        platform.transform.SetParent(parent);
        platform.transform.position = position;

        SpriteRenderer renderer = platform.AddComponent<SpriteRenderer>();
        renderer.sprite = ProceduralSpriteLibrary.GetGroundTile(color);
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = new Vector2(scale.x, scale.y);
        renderer.sortingOrder = -1;

        BoxCollider2D collider2D = platform.AddComponent<BoxCollider2D>();
        collider2D.size = new Vector2(scale.x, scale.y);
        collider2D.offset = Vector2.zero;
    }

    private static EnemyPatrol CreateEnemy(Transform parent, string objectName, Vector3 position, float patrolDistance, Color color)
    {
        GameObject enemy = new GameObject(objectName);
        enemy.transform.SetParent(parent);
        enemy.transform.position = position;
        enemy.transform.localScale = Vector3.one;

        string archetype = objectName.Contains("Ninja") ? "ninja" : objectName.Contains("Guard") ? "guard" : "bandit";
        CreateShadow(enemy.transform, new Vector3(0f, -0.34f, 0f), new Vector3(0.85f, 0.28f, 1f));
        CreateVisualSprite(enemy.transform, "Visual", ProceduralSpriteLibrary.GetEnemySprite(archetype, color), Color.white, new Vector3(1.1f, 1.1f, 1f), Vector3.zero, 5);

        Rigidbody2D rigidbody2D = enemy.AddComponent<Rigidbody2D>();
        rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        rigidbody2D.gravityScale = 0f;
        rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;

        CapsuleCollider2D collider2D = enemy.AddComponent<CapsuleCollider2D>();
        collider2D.size = new Vector2(0.8f, 0.8f);

        Health health = enemy.AddComponent<Health>();
        health.Configure(2, true);

        EnemyPatrol patrol = enemy.AddComponent<EnemyPatrol>();
        patrol.Configure(patrolDistance, 2f, 1);
        enemy.AddComponent<CharacterVisuals>();
        enemy.SetActive(false);
        return patrol;
    }

    private static EnemyPatrol CreateBossEnemy(Transform parent, string objectName, Vector3 position, float patrolDistance, Color bodyColor, Color eyeColor)
    {
        GameObject boss = new GameObject(objectName);
        boss.transform.SetParent(parent);
        boss.transform.position = position;
        boss.transform.localScale = Vector3.one;

        CreateShadow(boss.transform, new Vector3(0f, -0.45f, 0f), new Vector3(1.2f, 0.36f, 1f));
        CreateVisualSprite(boss.transform, "Visual", ProceduralSpriteLibrary.GetBossSprite(bodyColor, eyeColor), Color.white, new Vector3(1.8f, 1.8f, 1f), new Vector3(0f, 0.04f, 0f), 8);

        Rigidbody2D rigidbody2D = boss.AddComponent<Rigidbody2D>();
        rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        rigidbody2D.gravityScale = 0f;
        rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;

        CapsuleCollider2D collider2D = boss.AddComponent<CapsuleCollider2D>();
        collider2D.size = new Vector2(1.15f, 1.35f);

        Health health = boss.AddComponent<Health>();
        health.Configure(6, true);
        KnightGameManager.Instance?.RegisterBoss(health, "Kuro Boss");

        EnemyPatrol patrol = boss.AddComponent<EnemyPatrol>();
        patrol.Configure(patrolDistance, 2.35f, 2);
        patrol.ConfigureProjectileAttack(7.2f, 1.8f, 9.5f, 1, eyeColor);
        boss.AddComponent<CharacterVisuals>();
        boss.SetActive(false);
        return patrol;
    }

    private static void CreateCoin(Transform parent, string objectName, Vector3 position)
    {
        GameObject coin = new GameObject(objectName);
        coin.transform.SetParent(parent);
        coin.transform.position = position;

        SpriteRenderer renderer = coin.AddComponent<SpriteRenderer>();
        renderer.sprite = ProceduralSpriteLibrary.GetCoinSprite();
        renderer.sortingOrder = 4;
        coin.transform.localScale = new Vector3(0.9f, 0.9f, 1f);

        CircleCollider2D collider2D = coin.AddComponent<CircleCollider2D>();
        collider2D.isTrigger = true;
        coin.AddComponent<CoinCollectible>();
    }

    public static void CreateHealingPickup(Transform parent, string objectName, Vector3 position, int healAmount)
    {
        GameObject pickup = new GameObject(objectName);
        pickup.transform.SetParent(parent);
        pickup.transform.position = position;
        pickup.transform.localScale = new Vector3(0.9f, 0.9f, 1f);

        SpriteRenderer renderer = pickup.AddComponent<SpriteRenderer>();
        renderer.sprite = ProceduralSpriteLibrary.GetHeartSprite();
        renderer.sortingOrder = 4;

        CircleCollider2D collider2D = pickup.AddComponent<CircleCollider2D>();
        collider2D.isTrigger = true;

        HealingPickup healingPickup = pickup.AddComponent<HealingPickup>();
        SetSerializedReference(healingPickup, "healAmount", healAmount);
    }

    private static void CreateCheckpoint(Transform parent, string objectName, Vector3 position)
    {
        GameObject checkpoint = new GameObject(objectName);
        checkpoint.transform.SetParent(parent);
        checkpoint.transform.position = position;

        SpriteRenderer poleRenderer = checkpoint.AddComponent<SpriteRenderer>();
        poleRenderer.sprite = ProceduralSpriteLibrary.GetPoleSprite();
        poleRenderer.drawMode = SpriteDrawMode.Tiled;
        poleRenderer.size = new Vector2(0.3f, 1.8f);

        BoxCollider2D poleCollider = checkpoint.AddComponent<BoxCollider2D>();
        poleCollider.isTrigger = true;
        poleCollider.size = new Vector2(0.3f, 1.8f);

        GameObject flag = new GameObject("Flag");
        flag.transform.SetParent(checkpoint.transform);
        flag.transform.localPosition = new Vector3(0.55f, 0.35f, 0f);
        flag.transform.localScale = new Vector3(1.1f, 0.8f, 1f);

        SpriteRenderer flagRenderer = flag.AddComponent<SpriteRenderer>();
        flagRenderer.sprite = ProceduralSpriteLibrary.GetFlagSprite();
        flagRenderer.sortingOrder = 2;

        GameObject respawnPoint = new GameObject("RespawnPoint");
        respawnPoint.transform.SetParent(checkpoint.transform);
        respawnPoint.transform.localPosition = new Vector3(0f, 1f, 0f);

        CheckpointFlag checkpointFlag = checkpoint.AddComponent<CheckpointFlag>();
        SetSerializedReference(checkpointFlag, "respawnPoint", respawnPoint.transform);
    }

    private static void CreateSpike(Transform parent, string objectName, Vector3 position, Vector3 scale)
    {
        GameObject spike = new GameObject(objectName);
        spike.transform.SetParent(parent);
        spike.transform.position = position;

        SpriteRenderer renderer = spike.AddComponent<SpriteRenderer>();
        renderer.sprite = ProceduralSpriteLibrary.GetSpikeSprite();
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = new Vector2(scale.x, scale.y);

        BoxCollider2D collider2D = spike.AddComponent<BoxCollider2D>();
        collider2D.isTrigger = true;
        collider2D.size = new Vector2(scale.x, scale.y);
        spike.AddComponent<HazardSpike>();
    }

    private static void CreateGoalPortal(Transform parent, string objectName, Vector3 position)
    {
        GameObject portal = new GameObject(objectName);
        portal.transform.SetParent(parent);
        portal.transform.position = position;
        portal.transform.localScale = new Vector3(1.4f, 2.2f, 1f);

        SpriteRenderer renderer = portal.AddComponent<SpriteRenderer>();
        renderer.sprite = ProceduralSpriteLibrary.GetPortalSprite();
        renderer.sortingOrder = 3;

        CapsuleCollider2D collider2D = portal.AddComponent<CapsuleCollider2D>();
        collider2D.isTrigger = true;
        portal.AddComponent<GoalPortal>();
    }

    private static ArenaGate CreateGate(Transform parent, string objectName, Vector3 position, Vector3 scale)
    {
        GameObject gate = new GameObject(objectName);
        gate.transform.SetParent(parent);
        gate.transform.position = position;

        SpriteRenderer renderer = gate.AddComponent<SpriteRenderer>();
        renderer.sprite = ProceduralSpriteLibrary.GetGateSprite();
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = new Vector2(scale.x, scale.y);

        BoxCollider2D collider2D = gate.AddComponent<BoxCollider2D>();
        collider2D.size = new Vector2(scale.x, scale.y);

        ArenaGate arenaGate = gate.AddComponent<ArenaGate>();
        arenaGate.SetOpen(true);
        return arenaGate;
    }

    private static void CreateMovingPlatform(Transform parent, string objectName, Vector3 position, Vector3 targetPosition, Vector3 scale, Color color)
    {
        GameObject platform = new GameObject(objectName);
        platform.transform.SetParent(parent);
        platform.transform.position = position;

        SpriteRenderer renderer = platform.AddComponent<SpriteRenderer>();
        renderer.sprite = ProceduralSpriteLibrary.GetStoneTile(color);
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = new Vector2(scale.x, scale.y);
        renderer.sortingOrder = -1;

        BoxCollider2D collider2D = platform.AddComponent<BoxCollider2D>();
        collider2D.size = new Vector2(scale.x, scale.y);

        Rigidbody2D rigidbody2D = platform.AddComponent<Rigidbody2D>();
        rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
        rigidbody2D.gravityScale = 0f;

        MovingPlatform movingPlatform = platform.AddComponent<MovingPlatform>();
        movingPlatform.Configure(targetPosition, 1.6f);
    }

    private static void CreateEncounter(Transform parent, string objectName, Vector3 position, Vector3 scale, string label, int healReward, ArenaGate gate, params EnemyPatrol[] enemies)
    {
        GameObject encounter = new GameObject(objectName);
        encounter.transform.SetParent(parent);
        encounter.transform.position = position;
        encounter.transform.localScale = scale;

        BoxCollider2D trigger = encounter.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;

        ArenaEncounter arenaEncounter = encounter.AddComponent<ArenaEncounter>();
        arenaEncounter.Setup(new List<ArenaGate> { gate }, new List<EnemyPatrol>(enemies), label, healReward);
    }

    private static void CreateBackdropPanel(Transform parent, string objectName, Sprite sprite, Vector3 position, Vector2 size, Color color, int sortingOrder, Transform parallaxTarget = null, Vector2? parallaxFactor = null)
    {
        GameObject panel = new GameObject(objectName);
        panel.transform.SetParent(parent);
        panel.transform.position = position;

        SpriteRenderer renderer = panel.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = size;
        renderer.sortingOrder = sortingOrder;

        if (parallaxTarget != null && parallaxFactor.HasValue)
        {
            ParallaxLayer parallax = panel.AddComponent<ParallaxLayer>();
            parallax.Setup(parallaxTarget, parallaxFactor.Value);
        }
    }

    private static void CreateParallaxDecor(Transform parent, string objectName, Sprite sprite, Vector3 position, Vector2 scale, Color color, int sortingOrder, Transform parallaxTarget, Vector2 parallaxFactor)
    {
        GameObject decor = new GameObject(objectName);
        decor.transform.SetParent(parent);
        decor.transform.position = position;
        decor.transform.localScale = new Vector3(scale.x, scale.y, 1f);

        SpriteRenderer renderer = decor.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;

        ParallaxLayer parallax = decor.AddComponent<ParallaxLayer>();
        parallax.Setup(parallaxTarget, parallaxFactor);
    }

    private static void CreateForegroundProps(Transform parent, Transform playerTarget)
    {
        CreateParallaxDecor(parent, "Grass_A", ProceduralSpriteLibrary.GetGrassSprite(new Color(0.28f, 0.52f, 0.26f)), new Vector3(5.5f, -2.28f, 2f), new Vector2(1.2f, 0.85f), Color.white, 12, playerTarget, new Vector2(0.95f, 0f));
        CreateParallaxDecor(parent, "Grass_B", ProceduralSpriteLibrary.GetGrassSprite(new Color(0.26f, 0.48f, 0.24f)), new Vector3(9.8f, -2.28f, 2f), new Vector2(1.4f, 0.9f), Color.white, 12, playerTarget, new Vector2(0.95f, 0f));
        CreateParallaxDecor(parent, "Grass_C", ProceduralSpriteLibrary.GetGrassSprite(new Color(0.24f, 0.46f, 0.22f)), new Vector3(18.4f, -2.28f, 2f), new Vector2(1.25f, 0.82f), Color.white, 12, playerTarget, new Vector2(0.95f, 0f));
        CreateParallaxDecor(parent, "Grass_D", ProceduralSpriteLibrary.GetGrassSprite(new Color(0.27f, 0.5f, 0.25f)), new Vector3(31.2f, -2.28f, 2f), new Vector2(1.4f, 0.9f), Color.white, 12, playerTarget, new Vector2(0.95f, 0f));

        CreateParallaxDecor(parent, "Lantern_A", ProceduralSpriteLibrary.GetLanternSprite(), new Vector3(15.5f, 0.1f, 3f), new Vector2(1.2f, 1.9f), Color.white, 9, playerTarget, new Vector2(0.82f, 0f));
        CreateParallaxDecor(parent, "Lantern_B", ProceduralSpriteLibrary.GetLanternSprite(), new Vector3(27.6f, 0.25f, 3f), new Vector2(1.25f, 2f), Color.white, 9, playerTarget, new Vector2(0.82f, 0f));
        CreateParallaxDecor(parent, "LanternGlow_A", ProceduralSpriteLibrary.GetGlowOrbSprite(new Color(1f, 0.78f, 0.34f, 0.62f)), new Vector3(15.5f, 0.4f, 3.1f), new Vector2(2.5f, 2.5f), Color.white, 8, playerTarget, new Vector2(0.82f, 0f));
        CreateParallaxDecor(parent, "LanternGlow_B", ProceduralSpriteLibrary.GetGlowOrbSprite(new Color(1f, 0.78f, 0.34f, 0.6f)), new Vector3(27.6f, 0.55f, 3.1f), new Vector2(2.6f, 2.6f), Color.white, 8, playerTarget, new Vector2(0.82f, 0f));
        CreateParallaxDecor(parent, "Firefly_A", ProceduralSpriteLibrary.GetGlowOrbSprite(new Color(0.86f, 1f, 0.72f, 0.45f)), new Vector3(11.8f, -0.15f, 3.2f), new Vector2(0.5f, 0.5f), Color.white, 8, playerTarget, new Vector2(0.88f, 0f));
        CreateParallaxDecor(parent, "Firefly_B", ProceduralSpriteLibrary.GetGlowOrbSprite(new Color(0.76f, 0.97f, 0.72f, 0.4f)), new Vector3(19.7f, 0.3f, 3.2f), new Vector2(0.42f, 0.42f), Color.white, 8, playerTarget, new Vector2(0.88f, 0f));
        CreateParallaxDecor(parent, "Firefly_C", ProceduralSpriteLibrary.GetGlowOrbSprite(new Color(0.88f, 1f, 0.82f, 0.35f)), new Vector3(30.5f, 0.55f, 3.2f), new Vector2(0.46f, 0.46f), Color.white, 8, playerTarget, new Vector2(0.88f, 0f));

        CreateParallaxDecor(parent, "Bamboo_A", ProceduralSpriteLibrary.GetBambooSprite(new Color(0.24f, 0.42f, 0.22f)), new Vector3(3.2f, -0.1f, 4f), new Vector2(3.5f, 6.5f), Color.white, -5, playerTarget, new Vector2(0.55f, 0f));
        CreateParallaxDecor(parent, "Bamboo_B", ProceduralSpriteLibrary.GetBambooSprite(new Color(0.18f, 0.33f, 0.2f)), new Vector3(14.8f, -0.2f, 4f), new Vector2(4f, 7f), Color.white, -5, playerTarget, new Vector2(0.54f, 0f));
        CreateParallaxDecor(parent, "Bamboo_C", ProceduralSpriteLibrary.GetBambooSprite(new Color(0.2f, 0.36f, 0.2f)), new Vector3(24.6f, -0.15f, 4f), new Vector2(3.8f, 6.8f), Color.white, -5, playerTarget, new Vector2(0.54f, 0f));
        CreateParallaxDecor(parent, "Bamboo_D", ProceduralSpriteLibrary.GetBambooSprite(new Color(0.18f, 0.31f, 0.19f)), new Vector3(36.2f, -0.1f, 4f), new Vector2(4.2f, 7.2f), Color.white, -5, playerTarget, new Vector2(0.54f, 0f));
    }

    private static void CreateNightSkyDetails(Transform parent, Transform playerTarget)
    {
        CreateParallaxDecor(parent, "Star_A", ProceduralSpriteLibrary.GetStarSprite(), new Vector3(5f, 7.9f, 13.8f), new Vector2(0.32f, 0.32f), new Color(1f, 0.96f, 0.72f, 0.95f), -58, playerTarget, new Vector2(0.015f, 0f));
        CreateParallaxDecor(parent, "Star_B", ProceduralSpriteLibrary.GetStarSprite(), new Vector3(10.8f, 6.3f, 13.8f), new Vector2(0.24f, 0.24f), new Color(0.92f, 0.97f, 1f, 0.8f), -58, playerTarget, new Vector2(0.02f, 0f));
        CreateParallaxDecor(parent, "Star_C", ProceduralSpriteLibrary.GetStarSprite(), new Vector3(16.4f, 7.1f, 13.8f), new Vector2(0.28f, 0.28f), new Color(1f, 0.92f, 0.66f, 0.88f), -58, playerTarget, new Vector2(0.018f, 0f));
        CreateParallaxDecor(parent, "Star_D", ProceduralSpriteLibrary.GetStarSprite(), new Vector3(23.8f, 6.8f, 13.8f), new Vector2(0.22f, 0.22f), new Color(0.88f, 0.95f, 1f, 0.76f), -58, playerTarget, new Vector2(0.018f, 0f));
        CreateParallaxDecor(parent, "Star_E", ProceduralSpriteLibrary.GetStarSprite(), new Vector3(31.6f, 8.1f, 13.8f), new Vector2(0.26f, 0.26f), new Color(1f, 0.96f, 0.78f, 0.92f), -58, playerTarget, new Vector2(0.017f, 0f));
        CreateParallaxDecor(parent, "Star_F", ProceduralSpriteLibrary.GetStarSprite(), new Vector3(37.8f, 6.5f, 13.8f), new Vector2(0.3f, 0.3f), new Color(0.9f, 0.96f, 1f, 0.82f), -58, playerTarget, new Vector2(0.02f, 0f));
        CreateParallaxDecor(parent, "MoonGlow", ProceduralSpriteLibrary.GetGlowOrbSprite(new Color(0.96f, 0.92f, 0.72f, 0.24f)), new Vector3(29f, 7.5f, 13.9f), new Vector2(5.8f, 5.8f), Color.white, -59, playerTarget, new Vector2(0.025f, 0f));
    }

    private static void EnsurePlayerPresentation(GameObject player)
    {
        if (player == null)
        {
            return;
        }

        SpriteRenderer existingRenderer = player.GetComponent<SpriteRenderer>();
        if (existingRenderer != null)
        {
            existingRenderer.enabled = false;
        }

        Transform visual = player.transform.Find("Visual");
        if (visual == null)
        {
            visual = CreateVisualSprite(player.transform, "Visual", ProceduralSpriteLibrary.GetKnightSprite(), Color.white, new Vector3(1.2f, 1.2f, 1f), new Vector3(0f, -0.05f, 0f), 10);
        }

        if (player.transform.Find("Shadow") == null)
        {
            CreateShadow(player.transform, new Vector3(0f, -0.45f, 0f), new Vector3(0.92f, 0.32f, 1f));
        }

        if (player.GetComponent<CharacterVisuals>() == null)
        {
            player.AddComponent<CharacterVisuals>();
        }
    }

    private static Transform CreateVisualSprite(Transform parent, string objectName, Sprite sprite, Color color, Vector3 scale, Vector3 localPosition, int sortingOrder = 0)
    {
        GameObject spriteObject = new GameObject(objectName);
        spriteObject.transform.SetParent(parent);
        spriteObject.transform.localPosition = localPosition;
        spriteObject.transform.localRotation = Quaternion.identity;
        spriteObject.transform.localScale = scale;

        SpriteRenderer renderer = spriteObject.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;
        return spriteObject.transform;
    }

    private static void CreateShadow(Transform parent, Vector3 localPosition, Vector3 scale)
    {
        GameObject shadowObject = new GameObject("Shadow");
        shadowObject.transform.SetParent(parent);
        shadowObject.transform.localPosition = localPosition;
        shadowObject.transform.localRotation = Quaternion.identity;
        shadowObject.transform.localScale = scale;

        SpriteRenderer renderer = shadowObject.AddComponent<SpriteRenderer>();
        renderer.sprite = ProceduralSpriteLibrary.GetShadowSprite();
        renderer.color = Color.white;
        renderer.sortingOrder = -5;
    }

    private static void SetSerializedReference<T>(T instance, string fieldName, object value) where T : class
    {
        var field = typeof(T).GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null)
        {
            field.SetValue(instance, value);
        }
    }
}
