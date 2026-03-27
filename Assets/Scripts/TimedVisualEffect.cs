using UnityEngine;

public class TimedVisualEffect : MonoBehaviour
{
    [SerializeField] private float lifetime = 0.18f;
    [SerializeField] private Vector3 velocity = new Vector3(0f, 0.2f, 0f);
    [SerializeField] private Vector3 endScale = Vector3.one * 1.25f;

    private SpriteRenderer spriteRenderer;
    private Color initialColor = Color.white;
    private Vector3 startScale = Vector3.one;
    private float elapsed;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            initialColor = spriteRenderer.color;
        }

        startScale = transform.localScale;
    }

    public void Configure(float newLifetime, Vector3 newVelocity, Vector3 newEndScale)
    {
        lifetime = newLifetime;
        velocity = newVelocity;
        endScale = newEndScale;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float t = lifetime <= 0f ? 1f : Mathf.Clamp01(elapsed / lifetime);

        transform.position += velocity * Time.deltaTime;
        transform.localScale = Vector3.Lerp(startScale, endScale, t);

        if (spriteRenderer != null)
        {
            Color color = initialColor;
            color.a = Mathf.Lerp(initialColor.a, 0f, t);
            spriteRenderer.color = color;
        }

        if (elapsed >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
