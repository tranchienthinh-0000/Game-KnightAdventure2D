using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector2 parallaxFactor = new Vector2(0.2f, 0.05f);
    [SerializeField] private bool ignoreVertical = true;

    private Vector3 startPosition;
    private Vector3 targetStartPosition;

    private void Awake()
    {
        startPosition = transform.position;
        if (target != null)
        {
            targetStartPosition = target.position;
        }
    }

    public void Setup(Transform followTarget, Vector2 factor)
    {
        target = followTarget;
        parallaxFactor = factor;
        startPosition = transform.position;
        if (target != null)
        {
            targetStartPosition = target.position;
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 delta = target.position - targetStartPosition;
        if (ignoreVertical)
        {
            delta.y = 0f;
        }

        transform.position = startPosition + new Vector3(delta.x * parallaxFactor.x, delta.y * parallaxFactor.y, 0f);
    }
}
