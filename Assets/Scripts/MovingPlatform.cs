using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Vector3 pointA;
    [SerializeField] private Vector3 pointB;
    [SerializeField] private float moveSpeed = 2f;

    private Rigidbody2D rb;
    private float travel;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
    }

    private void Start()
    {
        pointA = transform.position;
        if (pointB == Vector3.zero)
        {
            pointB = transform.position + Vector3.right * 4f;
        }
    }

    public void Configure(Vector3 targetPoint, float speed)
    {
        pointA = transform.position;
        pointB = targetPoint;
        moveSpeed = speed;
    }

    private void FixedUpdate()
    {
        travel += Time.fixedDeltaTime * moveSpeed;
        float t = (Mathf.Sin(travel) + 1f) * 0.5f;
        Vector3 nextPosition = Vector3.Lerp(pointA, pointB, t);
        rb.MovePosition(nextPosition);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponentInParent<PlayerController>() != null)
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.GetComponentInParent<PlayerController>() != null)
        {
            collision.transform.SetParent(null);
        }
    }
}
