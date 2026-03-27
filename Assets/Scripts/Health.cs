using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private bool destroyOnDeath = false;
    [SerializeField] private float destroyDelay = 0f;
    [SerializeField] private Color hurtColor = new Color(1f, 0.45f, 0.45f, 1f);

    private SpriteRenderer spriteRenderer;
    private Color originalColor = Color.white;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    public event Action<Health> Damaged;
    public event Action<Health> Died;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    public void Configure(int healthAmount, bool shouldDestroyOnDeath)
    {
        maxHealth = Mathf.Max(1, healthAmount);
        CurrentHealth = Mathf.Clamp(CurrentHealth, 1, maxHealth);
        destroyOnDeath = shouldDestroyOnDeath;
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0)
        {
            return;
        }

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        Damaged?.Invoke(this);
        if (GetComponent<PlayerController>() != null)
        {
            ProceduralAudioManager.Instance?.PlayPlayerHit();
        }
        else if (CurrentHealth > 0)
        {
            ProceduralAudioManager.Instance?.PlayEnemyHit();
        }

        if (spriteRenderer != null)
        {
            StopAllCoroutines();
            StartCoroutine(FlashHurtColor());
        }

        if (CurrentHealth <= 0)
        {
            IsDead = true;
            EnemyPatrol enemy = GetComponent<EnemyPatrol>();
            ProceduralAudioManager.Instance?.PlayEnemyDefeat(enemy != null && gameObject.name.Contains("Kuro"));
            Died?.Invoke(this);

            if (destroyOnDeath)
            {
                Destroy(gameObject, destroyDelay);
            }
        }
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0)
        {
            return;
        }

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
    }

    public void ResetHealthToMax()
    {
        IsDead = false;
        CurrentHealth = maxHealth;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    private System.Collections.IEnumerator FlashHurtColor()
    {
        spriteRenderer.color = hurtColor;
        yield return new WaitForSeconds(0.1f);
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }
}
