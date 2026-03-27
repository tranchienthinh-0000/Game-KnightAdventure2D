using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class HazardSpike : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private Vector2 knockback = new Vector2(0f, 7f);
    [SerializeField] private float damageCooldown = 0.5f;

    private float nextDamageTime;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDamage(other);
    }

    private void TryDamage(Collider2D other)
    {
        if (Time.time < nextDamageTime)
        {
            return;
        }

        PlayerController player = other.GetComponentInParent<PlayerController>();
        Health playerHealth = other.GetComponentInParent<Health>();
        if (player == null || playerHealth == null || player.IsDead || player.IsInvulnerable)
        {
            return;
        }

        playerHealth.TakeDamage(damage);
        player.ApplyKnockback(knockback);
        nextDamageTime = Time.time + damageCooldown;
    }
}
