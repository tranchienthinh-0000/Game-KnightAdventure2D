using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CheckpointFlag : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private Color inactiveColor = new Color(0.45f, 0.45f, 0.45f, 1f);
    [SerializeField] private Color activeColor = new Color(0.95f, 0.84f, 0.2f, 1f);

    private SpriteRenderer spriteRenderer;
    private bool activated;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = inactiveColor;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || other.GetComponentInParent<PlayerController>() == null)
        {
            return;
        }

        activated = true;
        Vector3 targetPoint = respawnPoint != null ? respawnPoint.position : transform.position + Vector3.up;
        KnightGameManager.Instance?.SetCheckpoint(targetPoint);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = activeColor;
        }
    }
}
