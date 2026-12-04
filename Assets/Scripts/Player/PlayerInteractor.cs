using TMPro;
using UnityEngine;

// Press E to use the nearest IInteractable. Same OverlapCircleAll + LayerMask idea as AOL-HD's
// TimeHealthDrained, pulled out into its own component.
public class PlayerInteractor : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private Transform detectionPoint;          // defaults to this transform
    [SerializeField] private float detectionRadius = 1.2f;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("Prompt UI (optional)")]
    [SerializeField] private GameObject promptRoot;             // e.g. a small panel near the bottom of the screen
    [SerializeField] private TextMeshProUGUI promptText;

    public PlayerMovement Movement { get; private set; }

    private IInteractable current;
    private int lastBusyFrame = -10;

    void Awake()
    {
        Movement = GetComponent<PlayerMovement>();
        if (detectionPoint == null) detectionPoint = transform;
    }

    void Update()
    {
        bool busy = PauseMenu.IsPaused || (Movement != null && !Movement.IsMovementEnabled());
        if (busy)
        {
            lastBusyFrame = Time.frameCount;
            SetPrompt(null);
            return;
        }

        current = FindNearest();
        SetPrompt(current);

        // Skip the frame right after a dialogue/minigame closes, so the E press that
        // closed it doesn't instantly start the same conversation again.
        bool justFreed = Time.frameCount - lastBusyFrame <= 1;

        if (current != null && !justFreed && Input.GetKeyDown(interactKey))
        {
            current.Interact(this);
        }
    }

    private IInteractable FindNearest()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(detectionPoint.position, detectionRadius, interactableLayer);

        IInteractable nearest = null;
        float bestDistance = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            if (!hit.TryGetComponent(out IInteractable interactable)) continue;
            if (!interactable.CanInteract()) continue;

            float distance = Vector2.Distance(detectionPoint.position, hit.transform.position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = interactable;
            }
        }
        return nearest;
    }

    private void SetPrompt(IInteractable target)
    {
        if (promptRoot == null) return;

        bool show = target != null;
        if (promptRoot.activeSelf != show) promptRoot.SetActive(show);

        if (show && promptText != null)
        {
            promptText.text = $"[{interactKey}] {GameManager.Format(target.GetPromptText())}";
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Transform point = detectionPoint != null ? detectionPoint : transform;
        Gizmos.DrawWireSphere(point.position, detectionRadius);
    }
}
