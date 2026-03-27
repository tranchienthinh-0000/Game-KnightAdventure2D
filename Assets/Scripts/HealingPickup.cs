using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class HealingPickup : MonoBehaviour
{
    [SerializeField] private int healAmount = 1;
    [SerializeField] private float bobHeight = 0.15f;
    [SerializeField] private float bobSpeed = 5f;

    private Vector3 startPosition;

    private void Awake()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        transform.position = startPosition + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() == null)
        {
            return;
        }

        Health playerHealth = other.GetComponentInParent<Health>();
        if (playerHealth == null || playerHealth.IsDead || playerHealth.CurrentHealth >= playerHealth.MaxHealth)
        {
            return;
        }

        playerHealth.Heal(healAmount);
        ProceduralAudioManager.Instance?.PlayHeal();
        KnightGameManager.Instance?.SetStatus("Nhat duoc tim hoi mau.");
        Destroy(gameObject);
    }
}
