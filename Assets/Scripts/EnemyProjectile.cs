using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private int damage = 1;
    [SerializeField] private Vector2 knockback = new Vector2(4f, 2f);

    private Vector2 direction = Vector2.right;
    private float destroyTime;

    private void Awake()
    {
        destroyTime = Time.time + lifetime;
    }

    public void Configure(Vector2 newDirection, float newSpeed, int newDamage, float newLifetime, Vector2 newKnockback, Color projectileColor)
    {
        direction = newDirection.sqrMagnitude > 0.001f ? newDirection.normalized : Vector2.right;
        speed = newSpeed;
        damage = newDamage;
        lifetime = newLifetime;
        knockback = newKnockback;
        destroyTime = Time.time + lifetime;

        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.sprite = ProceduralSpriteLibrary.GetProjectileSprite(projectileColor);
            renderer.color = projectileColor;
            renderer.flipX = direction.x < 0f;
        }
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        if (Time.time >= destroyTime)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        Health playerHealth = other.GetComponentInParent<Health>();
        if (player == null || playerHealth == null || player.IsDead || player.IsInvulnerable)
        {
            return;
        }

        playerHealth.TakeDamage(damage);
        player.ApplyKnockback(new Vector2(Mathf.Sign(direction.x) * Mathf.Abs(knockback.x), knockback.y));
        Destroy(gameObject);
    }
}
