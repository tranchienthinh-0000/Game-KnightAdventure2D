using UnityEngine;

public class SimpleCameraFollow : MonoBehaviour
{
    public static SimpleCameraFollow Instance { get; private set; }

    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.5f, -10f);
    [SerializeField] private float smoothSpeed = 6f;
    [SerializeField] private float lookAheadDistance = 1.8f;
    [SerializeField] private float lookAheadSmoothness = 5f;

    private float shakeStrength;
    private float shakeTimer;
    private Vector3 previousTargetPosition;
    private float currentLookAhead;

    private void Awake()
    {
        Instance = this;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        if (target != null)
        {
            previousTargetPosition = target.position;
        }
    }

    public void Shake(float strength, float duration)
    {
        shakeStrength = Mathf.Max(shakeStrength, strength);
        shakeTimer = Mathf.Max(shakeTimer, duration);
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 desiredPosition = target.position + offset;
        float horizontalDelta = target.position.x - previousTargetPosition.x;
        float desiredLookAhead = Mathf.Abs(horizontalDelta) > 0.001f ? Mathf.Sign(horizontalDelta) * lookAheadDistance : 0f;
        currentLookAhead = Mathf.Lerp(currentLookAhead, desiredLookAhead, lookAheadSmoothness * Time.deltaTime);
        desiredPosition.x += currentLookAhead;
        desiredPosition.z = offset.z;
        previousTargetPosition = target.position;

        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.deltaTime;
            float currentStrength = shakeStrength * (shakeTimer / Mathf.Max(0.01f, shakeTimer + Time.deltaTime));
            Vector2 shakeOffset = UnityEngine.Random.insideUnitCircle * currentStrength;
            desiredPosition += new Vector3(shakeOffset.x, shakeOffset.y, 0f);
        }
        else
        {
            shakeStrength = 0f;
        }

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}
