using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One save slot button in the main menu. Set slotIndex to 0, 1, 2.
public class SaveSlotUI : MonoBehaviour
{
    [SerializeField] private int slotIndex = 0;
    [SerializeField] private Button slotButton;
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private Button deleteButton;   // optional

    private MainMenuController menu;

    public void Init(MainMenuController owner)
    {
        menu = owner;
        slotButton.onClick.AddListener(() => menu.OnSlotSelected(slotIndex));
        if (deleteButton != null) deleteButton.onClick.AddListener(() => menu.OnDeleteSlot(slotIndex));
    }

    public void Refresh(bool forNewGame)
    {
        SaveData data = SaveSystem.Load(slotIndex);
        bool hasSave = data != null;

        if (label != null)
        {
            if (hasSave)
            {
                int minutes = Mathf.FloorToInt(data.totalPlayTime / 60f);
                string progress = data.gameCompleted ? "Story complete" : $"Level {data.currentLevel + 1}";
                label.text = $"Slot {slotIndex + 1}: {data.playerName} & {data.crushName}\n{progress} | {minutes} min | {data.lastSaved}";
            }
            else
            {
                label.text = $"Slot {slotIndex + 1}: Empty";
            }
        }

        // New Game can use any slot; Load Game only slots with data.
        slotButton.interactable = forNewGame || hasSave;
        if (deleteButton != null) deleteButton.gameObject.SetActive(hasSave && !forNewGame);
    }
}
