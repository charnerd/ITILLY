// Anything the player can press E on: the crush, objects, minigame stations, NPCs.
// The object also needs a Collider2D (Is Trigger is fine) on the "Interactable" layer.
public interface IInteractable
{
    // Shown in the prompt, e.g. "Talk", "Tell a joke", "Take a photo".
    string GetPromptText();

    // Return false to hide the prompt (used up, locked until the attraction goal, etc.).
    bool CanInteract();

    void Interact(PlayerInteractor interactor);
}
