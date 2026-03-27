using UnityEngine;

public class CharacterVisuals : MonoBehaviour
{
    [SerializeField] private float bobAmount = 0.06f;
    [SerializeField] private float bobSpeed = 7f;
    [SerializeField] private float tiltAmount = 7f;
    [SerializeField] private float scaleLerpSpeed = 10f;
    [SerializeField] private float attackSquash = 0.22f;
    [SerializeField] private float hurtSquash = 0.18f;

    private Transform visualTarget;
    private PlayerController player;
    private EnemyPatrol enemy;
    private Health health;
    private Vector3 baseLocalPosition;
    private Vector3 currentScale = Vector3.one;
    private float attackPulse;
    private float hurtPulse;
    private float groundImpact;
    private float nextDashEchoTime;
    private bool wasGrounded;
    private bool canAnimateTransform;

    private void Awake()
    {
        Transform namedVisual = transform.Find("Visual");
        if (namedVisual != null)
        {
            visualTarget = namedVisual;
        }
        else
        {
            visualTarget = GetComponentInChildren<SpriteRenderer>()?.transform;
        }

        if (visualTarget == null)
        {
            visualTarget = transform;
        }

        baseLocalPosition = visualTarget.localPosition;
        canAnimateTransform = visualTarget != transform;
        player = GetComponent<PlayerController>();
        enemy = GetComponent<EnemyPatrol>();
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (player != null)
        {
            player.Attacked -= OnAttack;
            player.Attacked += OnAttack;
            player.Skilled -= OnSkill;
            player.Skilled += OnSkill;
        }

        if (health != null)
        {
            health.Damaged -= OnDamaged;
            health.Damaged += OnDamaged;
        }
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.Attacked -= OnAttack;
            player.Skilled -= OnSkill;
        }

        if (health != null)
        {
            health.Damaged -= OnDamaged;
        }
    }

    private void Update()
    {
        attackPulse = Mathf.MoveTowards(attackPulse, 0f, Time.deltaTime * 5f);
        hurtPulse = Mathf.MoveTowards(hurtPulse, 0f, Time.deltaTime * 6f);
        groundImpact = Mathf.MoveTowards(groundImpact, 0f, Time.deltaTime * 8f);

        float moveAmount = 0f;
        bool grounded = true;
        float facing = 1f;

        if (player != null)
        {
            moveAmount = Mathf.Abs(player.MoveInput);
            grounded = player.IsGrounded;
            facing = player.FacingDirection;
        }
        else if (enemy != null)
        {
            moveAmount = Mathf.Abs(enemy.CurrentMoveDirection);
            grounded = true;
            facing = enemy.FacingDirection;
        }

        if (!wasGrounded && grounded)
        {
            groundImpact = 1f;
        }

        wasGrounded = grounded;

        float airborneStretch = grounded ? 0f : 0.14f;
        float attackStretch = attackPulse * attackSquash;
        float hurtStretch = hurtPulse * hurtSquash;
        float squash = attackStretch + hurtStretch + groundImpact * 0.18f;
        Vector3 targetScale = new Vector3(1f + squash - airborneStretch * 0.25f, 1f - squash + airborneStretch, 1f);
        currentScale = Vector3.Lerp(currentScale, targetScale, Time.deltaTime * scaleLerpSpeed);

        float bob = grounded ? Mathf.Sin(Time.time * (bobSpeed + moveAmount * 4f)) * bobAmount * moveAmount : 0.05f;
        float tilt = -facing * moveAmount * tiltAmount + attackPulse * facing * 12f;

        if (player != null && player.IsDashing && Time.time >= nextDashEchoTime)
        {
            SpawnEffect(
                ProceduralSpriteLibrary.GetSlashSprite(new Color(0.54f, 0.95f, 1f, 0.9f)),
                new Vector3(-facing * 0.3f, 0.05f, 0f),
                new Vector3(0.9f, 0.65f, 1f),
                new Color(0.54f, 0.95f, 1f, 0.9f),
                0.12f,
                new Vector3(-facing * 0.15f, 0.04f, 0f));
            nextDashEchoTime = Time.time + 0.035f;
        }

        if (!canAnimateTransform)
        {
            return;
        }

        visualTarget.localPosition = baseLocalPosition + Vector3.up * bob;
        visualTarget.localRotation = Quaternion.Lerp(visualTarget.localRotation, Quaternion.Euler(0f, 0f, tilt), Time.deltaTime * 12f);
        visualTarget.localScale = new Vector3(currentScale.x, currentScale.y, 1f);
    }

    private void OnAttack()
    {
        attackPulse = 1f;
        if (player != null)
        {
            Color slashColor = player.ComboStep >= 3
                ? new Color(1f, 0.82f, 0.38f, 0.95f)
                : new Color(0.9f, 0.96f, 1f, 0.92f);
            float facing = Mathf.Sign(player.FacingDirection == 0f ? 1f : player.FacingDirection);
            SpawnEffect(
                ProceduralSpriteLibrary.GetSlashSprite(slashColor),
                new Vector3(facing * 0.8f, 0.12f, 0f),
                player.ComboStep >= 3 ? new Vector3(1.35f, 0.95f, 1f) : new Vector3(1.05f, 0.78f, 1f),
                slashColor,
                player.ComboStep >= 3 ? 0.22f : 0.16f,
                new Vector3(facing * 0.18f, 0.08f, 0f));
            SimpleCameraFollow.Instance?.Shake(player.ComboStep >= 3 ? 0.18f : 0.09f, player.ComboStep >= 3 ? 0.12f : 0.08f);
        }
    }

    private void OnDamaged(Health damagedHealth)
    {
        hurtPulse = 1f;
        SpawnEffect(
            ProceduralSpriteLibrary.GetHitSparkSprite(),
            new Vector3(0f, 0.36f, 0f),
            new Vector3(0.75f, 0.75f, 1f),
            Color.white,
            0.18f,
            new Vector3(0f, 0.12f, 0f));

        if (player != null)
        {
            SimpleCameraFollow.Instance?.Shake(0.16f, 0.1f);
        }
    }

    private void OnSkill()
    {
        attackPulse = 1.4f;
        if (player == null)
        {
            return;
        }

        float facing = Mathf.Sign(player.FacingDirection == 0f ? 1f : player.FacingDirection);
        SpawnEffect(
            ProceduralSpriteLibrary.GetSlashSprite(new Color(0.48f, 1f, 0.96f, 0.95f)),
            new Vector3(facing * 0.95f, 0.06f, 0f),
            new Vector3(1.85f, 1.05f, 1f),
            new Color(0.48f, 1f, 0.96f, 0.95f),
            0.22f,
            new Vector3(facing * 0.24f, 0.04f, 0f));
        SimpleCameraFollow.Instance?.Shake(0.24f, 0.14f);
    }

    private void SpawnEffect(Sprite sprite, Vector3 localOffset, Vector3 scale, Color color, float lifetime, Vector3 velocity)
    {
        if (sprite == null)
        {
            return;
        }

        GameObject effect = new GameObject("Effect");
        effect.transform.position = transform.position + localOffset;
        effect.transform.rotation = Quaternion.identity;
        effect.transform.localScale = scale;

        SpriteRenderer effectRenderer = effect.AddComponent<SpriteRenderer>();
        effectRenderer.sprite = sprite;
        effectRenderer.color = color;
        effectRenderer.sortingOrder = GetTopSortingOrder() + 1;
        effectRenderer.flipX = localOffset.x < 0f;

        TimedVisualEffect timedEffect = effect.AddComponent<TimedVisualEffect>();
        timedEffect.Configure(lifetime, velocity, scale * 1.35f);
    }

    private int GetTopSortingOrder()
    {
        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();
        int topOrder = 0;
        foreach (SpriteRenderer childRenderer in renderers)
        {
            topOrder = Mathf.Max(topOrder, childRenderer.sortingOrder);
        }

        return topOrder;
    }
}
