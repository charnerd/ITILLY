using System.Collections;
using UnityEngine;

// WASD / arrow keys, same feel as AOL-HD, but moves a Rigidbody2D so walls and props block you.
// Rigidbody2D setup: Body Type = Dynamic, Gravity Scale = 0, Freeze Rotation Z = on,
// Interpolate = Interpolate. Give the player a Collider2D and the tag "Player".
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    [Tooltip("Turn off for pure side-scrolling levels (left/right only).")]
    [SerializeField] private bool allowVerticalMovement = true;

    [Header("References (auto-found if left empty)")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Rigidbody2D rb;
    private Vector2 input;
    private int lockCount = 0;   // dialogue, minigames, stuns can each lock movement
    private bool hasSpeedParam;
    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        // Only drive the animator if it has a float parameter named "Speed" (Idle -> Walk when Speed > 0.1).
        if (animator != null)
        {
            foreach (AnimatorControllerParameter p in animator.parameters)
            {
                if (p.nameHash == SpeedHash && p.type == AnimatorControllerParameterType.Float) hasSpeedParam = true;
            }
        }
    }

    void Update()
    {
        if (!IsMovementEnabled() || PauseMenu.IsPaused)
        {
            input = Vector2.zero;
        }
        else
        {
            input.x = Input.GetAxisRaw("Horizontal");
            input.y = allowVerticalMovement ? Input.GetAxisRaw("Vertical") : 0f;
            input = Vector2.ClampMagnitude(input, 1f);   // no faster diagonals
        }

        if (spriteRenderer != null && input.x != 0f)
        {
            spriteRenderer.flipX = input.x < 0f;   // flip if your sprite faces right by default
        }

        if (hasSpeedParam) animator.SetFloat(SpeedHash, input.magnitude);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = input * speed;   // Unity 6 name (was rb.velocity)
    }

    // Kept the same method names as AOL-HD. Uses a counter so two systems
    // locking at once (e.g. a stun during dialogue) don't unlock each other early.
    public void DisableMovement()
    {
        lockCount++;
        input = Vector2.zero;
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    public void EnableMovement()
    {
        lockCount = Mathf.Max(0, lockCount - 1);
    }

    public bool IsMovementEnabled()
    {
        return lockCount == 0;
    }

    public void Stun(float seconds)
    {
        StartCoroutine(StunRoutine(seconds));
    }

    private IEnumerator StunRoutine(float seconds)
    {
        DisableMovement();
        if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 0.7f, 0.7f);
        yield return new WaitForSeconds(seconds);
        if (spriteRenderer != null) spriteRenderer.color = Color.white;
        EnableMovement();
    }
}
