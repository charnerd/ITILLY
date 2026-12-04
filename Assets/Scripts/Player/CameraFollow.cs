using UnityEngine;

// Smooth scrolling camera with working level bounds (AOL-HD declared minX/maxX but never used them).
// Put this on the Main Camera. Set the bounds to the camera's CENTER limits, not the level edges.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;          // auto-finds the "Player" tag if empty
    [SerializeField] private float smoothTime = 0.15f;
    [SerializeField] private Vector2 offset = new Vector2(0f, 1f);

    [Header("Side-scrolling")]
    [Tooltip("Keeps the camera's starting Y so it only scrolls left/right.")]
    [SerializeField] private bool lockY = false;

    [Header("Bounds")]
    [SerializeField] private bool useBounds = true;
    [SerializeField] private float minX = -10f;
    [SerializeField] private float maxX = 10f;
    [SerializeField] private float minY = -5f;
    [SerializeField] private float maxY = 5f;

    private Vector3 velocity;
    private float startY;

    void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null) target = player.transform;
        }
        startY = transform.position.y;

        if (target != null) transform.position = GetDesiredPosition();   // no swoop on level start
    }

    void LateUpdate()
    {
        if (target == null) return;
        transform.position = Vector3.SmoothDamp(transform.position, GetDesiredPosition(), ref velocity, smoothTime);
    }

    private Vector3 GetDesiredPosition()
    {
        Vector3 desired = new Vector3(target.position.x + offset.x, target.position.y + offset.y, transform.position.z);
        if (lockY) desired.y = startY;

        if (useBounds)
        {
            desired.x = Mathf.Clamp(desired.x, minX, maxX);
            desired.y = Mathf.Clamp(desired.y, minY, maxY);
        }
        return desired;
    }

    void OnDrawGizmosSelected()
    {
        if (!useBounds) return;
        Gizmos.color = Color.cyan;
        Vector3 center = new Vector3((minX + maxX) / 2f, (minY + maxY) / 2f, 0f);
        Vector3 size = new Vector3(maxX - minX, maxY - minY, 0f);
        Gizmos.DrawWireCube(center, size);
    }
}
