using UnityEngine;

// Put on a world object (the fountain, the dance floor) to start a minigame with E.
public class MinigameTrigger : MonoBehaviour, IInteractable
{
    [SerializeField] private string promptText = "Take a photo with {crush}";
    [SerializeField] private MinigameBase minigame;
    [SerializeField] private bool oneTimeOnly = true;
    [Tooltip("Optional conversation that plays before the minigame starts.")]
    [SerializeField] private DialogueData introDialogue;

    private bool hasPlayed;

    public string GetPromptText()
    {
        return promptText;
    }

    public bool CanInteract()
    {
        if (minigame == null || minigame.IsRunning || MinigameBase.AnyRunning) return false;
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsOpen) return false;
        return !(oneTimeOnly && hasPlayed);
    }

    public void Interact(PlayerInteractor interactor)
    {
        hasPlayed = true;

        if (introDialogue != null && DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(introDialogue, () => minigame.Begin(OnMinigameFinished));
        }
        else
        {
            minigame.Begin(OnMinigameFinished);
        }
    }

    private void OnMinigameFinished(int earned)
    {
        string sign = earned >= 0 ? "+" : "";
        ToastUI.Show(GameManager.Format($"{{crush}} had fun!  ({sign}{earned})"));
    }
}
