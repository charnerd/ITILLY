using UnityEngine;

// A level challenge: something that patrols and embarrasses you on contact
// (a crowd of freshmen, a frisbee, the "shh" librarian). Costs attraction and stuns you briefly.
// Setup: SpriteRenderer + Collider2D with Is Trigger ON. Patrol points can be empty child objects.
// A kinematic Rigidbody2D is added automatically so hits register even when the player stands still.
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

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2[] points;   // cached world positions so child points don't move with us
    private int pointIndex;
    private float waitTimer;
    private float nextHitTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;

        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        int count = patrolPoints != null ? patrolPoints.Length : 0;
        points = new Vector2[count];
        for (int i = 0; i < count; i++)
        {
            points[i] = patrolPoints[i].position;
        }

        if (count < 2) Debug.LogWarning($"{name}: needs at least 2 patrol points to move.");
    }

    void FixedUpdate()
    {
        if (points == null || points.Length < 2) return;

        if (waitTimer > 0f)
        {
            waitTimer -= Time.fixedDeltaTime;
            return;
        }

        Vector2 target = points[pointIndex];
        Vector2 next = Vector2.MoveTowards(rb.position, target, moveSpeed * Time.fixedDeltaTime);

        if (spriteRenderer != null && Mathf.Abs(target.x - rb.position.x) > 0.01f)
        {
            spriteRenderer.flipX = target.x < rb.position.x;
        }

        rb.MovePosition(next);

        if (Vector2.Distance(next, target) < 0.05f)
        {
            pointIndex = (pointIndex + 1) % points.Length;
            waitTimer = waitAtPoint;
        }
    }

    // Enter catches the first touch; Stay catches the player standing inside after the cooldown.
    void OnTriggerEnter2D(Collider2D other) { TryHit(other); }
    void OnTriggerStay2D(Collider2D other) { TryHit(other); }

        private void TryHit(Collider2D other)
    {
        if (!other.CompareTag("Player") || Time.time < nextHitTime) return;
        nextHitTime = Time.time + hitCooldown;

        Debug.Log($"{name} hit the player ({attractionPenalty})");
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

        PlayerMovement movement = other.GetComponent<PlayerMovement>();
        if (movement != null) movement.Stun(stunDuration);
    }
}