using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class EnemyPatrol : MonoBehaviour
{
    [SerializeField] private float patrolDistance = 2f;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float chaseRange = 4.5f;
    [SerializeField] private float verticalChaseTolerance = 1.8f;
    [SerializeField] private float chaseSpeedMultiplier = 1.25f;
    [SerializeField] private bool usesProjectileAttack;
    [SerializeField] private float projectileRange = 6f;
    [SerializeField] private float projectileCooldown = 2.2f;
    [SerializeField] private float projectileSpeed = 8f;
    [SerializeField] private float projectileLifetime = 3f;
    [SerializeField] private int projectileDamage = 1;
    [SerializeField] private Color projectileColor = new Color(0.95f, 0.3f, 0.2f, 1f);
    [SerializeField] private Vector2 projectileKnockback = new Vector2(4.5f, 2.5f);
    [SerializeField] private int touchDamage = 1;
    [SerializeField] private float damageCooldown = 1f;
    [SerializeField] private Vector2 knockback = new Vector2(5f, 3f);

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Health health;
    private ArenaEncounter encounter;
    private PlayerController playerTarget;
    private Vector2 startPosition;
    private float direction = 1f;
    private float nextDamageTime;
    private float currentMoveDirection;
    private float nextProjectileTime;
    private bool enraged;

    public float FacingDirection => direction;
    public float CurrentMoveDirection => currentMoveDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        health = GetComponent<Health>();
        startPosition = transform.position;
        playerTarget = FindAnyObjectByType<PlayerController>();
    }

    public void Configure(float newPatrolDistance, float newMoveSpeed, int newTouchDamage)
    {
        patrolDistance = newPatrolDistance;
        moveSpeed = newMoveSpeed;
        touchDamage = newTouchDamage;
    }

    public void ConfigureProjectileAttack(float attackRange, float attackCooldown, float attackSpeed, int damage, Color color)
    {
        usesProjectileAttack = true;
        projectileRange = attackRange;
        projectileCooldown = attackCooldown;
        projectileSpeed = attackSpeed;
        projectileDamage = damage;
        projectileColor = color;
    }

    public void AssignEncounter(ArenaEncounter owner)
    {
        encounter = owner;
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.Died += OnDied;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.Died -= OnDied;
        }
    }

    private void FixedUpdate()
    {
        if (health != null && health.IsDead)
        {
            return;
        }

        if (playerTarget == null)
        {
            playerTarget = FindAnyObjectByType<PlayerController>();
        }

        UpdateBossPhase();

        bool isChasing = ShouldChasePlayer();
        float speed = isChasing ? moveSpeed * chaseSpeedMultiplier : moveSpeed;
        float leashDistance = isChasing ? patrolDistance * 2.5f : patrolDistance;
        float moveDirection = direction;
        float nextX = rb.position.x + moveDirection * speed * Time.fixedDeltaTime;
        float minX = startPosition.x - leashDistance;
        float maxX = startPosition.x + leashDistance;

        if (isChasing)
        {
            float chaseOffsetX = playerTarget.transform.position.x - transform.position.x;
            moveDirection = Mathf.Abs(chaseOffsetX) <= 0.1f ? 0f : Mathf.Sign(chaseOffsetX);
            if (Mathf.Abs(moveDirection) > 0.01f)
            {
                direction = moveDirection;
            }

            nextX = rb.position.x + moveDirection * speed * Time.fixedDeltaTime;
        }
        else if (nextX <= minX || nextX >= maxX)
        {
            direction *= -1f;
            nextX = Mathf.Clamp(nextX, minX, maxX);
        }

        currentMoveDirection = moveDirection;
        nextX = Mathf.Clamp(nextX, minX, maxX);

        rb.MovePosition(new Vector2(nextX, startPosition.y));

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = direction < 0f;
        }

        TryFireProjectile();
    }

    private bool ShouldChasePlayer()
    {
        if (playerTarget == null || playerTarget.IsDead)
        {
            return false;
        }

        Vector3 offset = playerTarget.transform.position - transform.position;
        return Mathf.Abs(offset.y) <= verticalChaseTolerance && Mathf.Abs(offset.x) <= chaseRange;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamagePlayer(collision.collider);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamagePlayer(collision.collider);
    }

    private void TryFireProjectile()
    {
        if (!usesProjectileAttack || playerTarget == null || playerTarget.IsDead || Time.time < nextProjectileTime)
        {
            return;
        }

        Vector3 offset = playerTarget.transform.position - transform.position;
        if (Mathf.Abs(offset.y) > verticalChaseTolerance || Mathf.Abs(offset.x) > projectileRange || Mathf.Abs(offset.x) < 1.1f)
        {
            return;
        }

        direction = Mathf.Sign(offset.x);
        currentMoveDirection = 0f;
        nextProjectileTime = Time.time + projectileCooldown;
        ProceduralAudioManager.Instance?.PlayProjectile();

        SpawnProjectile(new Vector2(direction, 0f), new Vector3(direction * 0.95f, 0.15f, 0f));
        if (enraged)
        {
            SpawnProjectile(new Vector2(direction, 0.16f), new Vector3(direction * 0.8f, 0.45f, 0f));
            SpawnProjectile(new Vector2(direction, -0.16f), new Vector3(direction * 0.8f, -0.1f, 0f));
        }
    }

    private void TryDamagePlayer(Collider2D other)
    {
        if (Time.time < nextDamageTime || health != null && health.IsDead)
        {
            return;
        }

        Health playerHealth = other.GetComponentInParent<Health>();
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (playerHealth == null || player == null)
        {
            return;
        }

        if (player.IsInvulnerable)
        {
            return;
        }

        playerHealth.TakeDamage(touchDamage);
        Vector2 appliedKnockback = new Vector2(Mathf.Sign(player.transform.position.x - transform.position.x) * knockback.x, knockback.y);
        player.ApplyKnockback(appliedKnockback);
        nextDamageTime = Time.time + damageCooldown;
    }

    private void OnDied(Health deadHealth)
    {
        encounter?.NotifyEnemyDefeated(this);
        KnightGameManager.Instance?.NotifyEnemyDefeated();
    }

    private void UpdateBossPhase()
    {
        if (enraged || !usesProjectileAttack || health == null || health.MaxHealth <= 0)
        {
            return;
        }

        if ((float)health.CurrentHealth / health.MaxHealth > 0.5f)
        {
            return;
        }

        enraged = true;
        moveSpeed *= 1.2f;
        chaseSpeedMultiplier += 0.3f;
        projectileCooldown *= 0.65f;
        projectileSpeed += 2.2f;
        projectileDamage += 1;
        touchDamage += 1;
        projectileRange += 1.4f;
        projectileColor = Color.Lerp(projectileColor, Color.white, 0.28f);
        KnightGameManager.Instance?.SetStatus("Kuro Boss noi gian. Dan muu dan nhanh hon!");
    }

    private void SpawnProjectile(Vector2 shotDirection, Vector3 spawnOffset)
    {
        GameObject projectile = new GameObject($"{name}_Kunai");
        projectile.transform.position = transform.position + spawnOffset;
        projectile.transform.localScale = new Vector3(0.28f, 0.14f, 1f);

        SpriteRenderer renderer = projectile.AddComponent<SpriteRenderer>();
        renderer.sprite = ProceduralSpriteLibrary.GetProjectileSprite(projectileColor);
        renderer.color = projectileColor;

        CircleCollider2D collider2D = projectile.AddComponent<CircleCollider2D>();
        collider2D.isTrigger = true;

        EnemyProjectile enemyProjectile = projectile.AddComponent<EnemyProjectile>();
        enemyProjectile.Configure(shotDirection, projectileSpeed, projectileDamage, projectileLifetime, projectileKnockback, projectileColor);
    }
}
