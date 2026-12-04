using UnityEngine;

// A level challenge: something that patrols and embarrasses you on contact
// (a crowd of freshmen, a frisbee, the "shh" librarian). Costs attraction and stuns you briefly.
// Setup: SpriteRenderer + Collider2D with Is Trigger ON. Patrol points can be empty child objects.
public class AwkwardHazard : MonoBehaviour
{
    [Header("Patrol")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float waitAtPoint = 0.5f;

    [Header("Penalty")]
    [SerializeField] private int attractionPenalty = -5;
    [SerializeField] private float stunDuration = 0.75f;
    [SerializeField] private float hitCooldown = 2f;
    [SerializeField] private float knockbackDistance = 0.6f;
    [SerializeField] private AudioClip hitSfx;
    [SerializeField] private string[] hitMessages =
    {
        "You tripped in front of {crush}...",
        "Someone bumped your drink all over you.",
        "You waved at {crush}. {They} wasn't waving at you."
    };

    private Vector3[] points;   // cached world positions so child points don't move with us
    private int pointIndex;
    private float waitTimer;
    private float nextHitTime;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        points = new Vector3[patrolPoints != null ? patrolPoints.Length : 0];
        for (int i = 0; i < points.Length; i++)
        {
            points[i] = patrolPoints[i].position;
        }
    }

    void Update()
    {
        if (points.Length < 2 || PauseMenu.IsPaused) return;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        Vector3 target = points[pointIndex];
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        if (spriteRenderer != null && Mathf.Abs(target.x - transform.position.x) > 0.01f)
        {
            spriteRenderer.flipX = target.x < transform.position.x;
        }

        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            pointIndex = (pointIndex + 1) % points.Length;
            waitTimer = waitAtPoint;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || Time.time < nextHitTime) return;
        nextHitTime = Time.time + hitCooldown;

        AttractionMeter.Change(attractionPenalty, name);
        AudioManager.PlaySFX(hitSfx);

        if (hitMessages != null && hitMessages.Length > 0)
        {
            string message = hitMessages[Random.Range(0, hitMessages.Length)];
            ToastUI.Show($"{GameManager.Format(message)}  ({attractionPenalty})");
        }

        // Small push away so you don't get hit again the moment the cooldown ends.
        Vector2 away = ((Vector2)(other.transform.position - transform.position)).normalized;
        if (other.attachedRigidbody != null) other.attachedRigidbody.position += away * knockbackDistance;
        else other.transform.position += (Vector3)(away * knockbackDistance);

        PlayerMovement movement = other.GetComponent<PlayerMovement>();
        if (movement != null) movement.Stun(stunDuration);
    }
}
