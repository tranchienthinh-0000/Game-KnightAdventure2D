using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class GoalPortal : MonoBehaviour
{
    [SerializeField] private Color lockedColor = new Color(0.2f, 0.65f, 0.95f, 1f);
    [SerializeField] private Color unlockedColor = new Color(0.3f, 1f, 0.75f, 1f);

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = KnightGameManager.Instance != null && KnightGameManager.Instance.CanFinishLevel()
                ? unlockedColor
                : lockedColor;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() == null)
        {
            return;
        }

        if (KnightGameManager.Instance != null && KnightGameManager.Instance.CanFinishLevel())
        {
            ProceduralAudioManager.Instance?.PlayPortal();
            KnightGameManager.Instance.CompleteLevel();
        }
    }
}
