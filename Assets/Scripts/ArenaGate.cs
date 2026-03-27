using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class ArenaGate : MonoBehaviour
{
    [SerializeField] private Color closedColor = new Color(0.6f, 0.16f, 0.16f, 1f);
    [SerializeField] private Color openColor = new Color(0.18f, 0.62f, 0.26f, 1f);

    private BoxCollider2D gateCollider;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        gateCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetOpen(bool isOpen)
    {
        if (gateCollider != null)
        {
            gateCollider.enabled = !isOpen;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = isOpen ? openColor : closedColor;
        }
    }
}
