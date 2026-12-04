using UnityEngine;

// Put on the crush (or any NPC) to start a conversation with E.
// For a level's finale: tick requiresAttractionGoal + completesLevel. The prompt only appears
// once the attraction meter has passed the level's threshold.
public class DialogueTrigger : MonoBehaviour, IInteractable
{
    [Header("Dialogue")]
    [SerializeField] private string promptText = "Talk to {crush}";
    [SerializeField] private DialogueData dialogue;
    [Tooltip("Optional: played on every talk after the first.")]
    [SerializeField] private DialogueData repeatDialogue;
    [SerializeField] private bool oneTimeOnly = false;

    [Header("Level Finale")]
    [SerializeField] private bool requiresAttractionGoal = false;
    [SerializeField] private bool completesLevel = false;

    private bool hasPlayed;

    public string GetPromptText()
    {
        return promptText;
    }

    public bool CanInteract()
    {
        if (DialogueManager.Instance == null || DialogueManager.Instance.IsOpen) return false;
        if (oneTimeOnly && hasPlayed) return false;
        if (requiresAttractionGoal && (AttractionMeter.Instance == null || !AttractionMeter.Instance.GoalReached)) return false;
        return true;
    }

    public void Interact(PlayerInteractor interactor)
    {
        DialogueData toPlay = (hasPlayed && repeatDialogue != null) ? repeatDialogue : dialogue;
        DialogueManager.Instance.StartDialogue(toPlay, OnDialogueFinished);
    }

    private void OnDialogueFinished()
    {
        hasPlayed = true;

        // Re-check: a bad final choice can drop attraction back under the goal.
        bool goalStillMet = !requiresAttractionGoal || (AttractionMeter.Instance != null && AttractionMeter.Instance.GoalReached);

        if (completesLevel && LevelManager.Instance != null)
        {
            if (goalStillMet) LevelManager.Instance.CompleteLevel();
            else ToastUI.Show(GameManager.Format("That didn't land... win {crush} back first."));
        }
    }
}
