using UnityEngine;

// The "romance pieces" of a level: tell a joke, bring coffee, help pick up books, share notes...
// Each one changes attraction. Give it a success chance below 1 to make it a gamble.
public class InteractableActivity : MonoBehaviour, IInteractable
{
    [Header("Activity")]
    [SerializeField] private string promptText = "Tell a joke";
    [SerializeField] private int attractionChange = 5;
    [Tooltip("0 = unlimited uses")]
    [SerializeField] private int maxUses = 1;
    [SerializeField] private float cooldownSeconds = 0f;

    [Header("Risk (optional)")]
    [SerializeField, Range(0f, 1f)] private float successChance = 1f;
    [SerializeField] private int failAttractionChange = -3;

    [Header("Messages ({crush}, {they}, {them}, {their} work here)")]
    [SerializeField] private string successMessage = "{crush} laughed!";
    [SerializeField] private string failMessage = "...{crush} didn't get it.";

    [Header("Feedback")]
    [SerializeField] private AudioClip successSfx;
    [SerializeField] private AudioClip failSfx;
    [Tooltip("Optional: object to hide once the activity is used up (e.g. the dropped books).")]
    [SerializeField] private GameObject hideWhenUsedUp;

    private int timesUsed;
    private float nextUseTime;

    public string GetPromptText()
    {
        return promptText;
    }

    public bool CanInteract()
    {
        bool hasUsesLeft = maxUses <= 0 || timesUsed < maxUses;
        return hasUsesLeft && Time.time >= nextUseTime;
    }

    public void Interact(PlayerInteractor interactor)
    {
        if (!CanInteract()) return;

        timesUsed++;
        nextUseTime = Time.time + cooldownSeconds;

        bool success = Random.value <= successChance;
        int amount = success ? attractionChange : failAttractionChange;

        AttractionMeter.Change(amount, promptText);
        AudioManager.PlaySFX(success ? successSfx : failSfx);

        string message = success ? successMessage : failMessage;
        string sign = amount > 0 ? "+" : "";
        ToastUI.Show($"{GameManager.Format(message)}  ({sign}{amount})");

        if (!CanInteract() && maxUses > 0 && hideWhenUsedUp != null)
        {
            hideWhenUsedUp.SetActive(false);
        }
    }
}
