using TMPro;
using UnityEngine;
using UnityEngine.UI;

// MainMenu scene. Three panels:
//   mainPanel        - New Game / Load Game / Quit
//   slotPanel        - 3 SaveSlotUI buttons + Back (shared by New Game and Load Game)
//   levelSelectPanel - LevelSelectController (opens after a save is loaded)
public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject slotPanel;
    [SerializeField] private GameObject levelSelectPanel;

    [Header("Main Panel")]
    [SerializeField] private Button loadGameButton;

    [Header("Slot Panel")]
    [SerializeField] private TextMeshProUGUI slotPanelTitle;
    [SerializeField] private SaveSlotUI[] slots;

    [Header("Audio")]
    [SerializeField] private AudioClip menuMusic;

    private bool choosingForNewGame;
    private int pendingOverwriteSlot = -1;

    void Start()
    {
        Time.timeScale = 1f;
        AudioManager.PlayMusic(menuMusic);

        foreach (SaveSlotUI slot in slots)
        {
            slot.Init(this);
        }
        ShowPanel(mainPanel);
    }

    private void ShowPanel(GameObject panel)
    {
        mainPanel.SetActive(panel == mainPanel);
        slotPanel.SetActive(panel == slotPanel);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(panel == levelSelectPanel);

        if (panel == mainPanel && loadGameButton != null)
        {
            loadGameButton.interactable = SaveSystem.AnySaveExists();
        }
    }

    // ---------- Main panel buttons ----------

    public void OnNewGameButton()
    {
        choosingForNewGame = true;
        pendingOverwriteSlot = -1;
        if (slotPanelTitle != null) slotPanelTitle.text = "Choose a slot for your new story";
        RefreshSlots();
        ShowPanel(slotPanel);
    }

    public void OnLoadGameButton()
    {
        choosingForNewGame = false;
        if (slotPanelTitle != null) slotPanelTitle.text = "Load Game";
        RefreshSlots();
        ShowPanel(slotPanel);
    }

    public void OnQuitButton()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void OnBackButton()
    {
        ShowPanel(mainPanel);
    }

    // ---------- Slot panel ----------

    public void OnSlotSelected(int slot)
    {
        if (choosingForNewGame)
        {
            // Overwriting takes two clicks so nobody loses a save by accident.
            if (SaveSystem.HasSave(slot) && pendingOverwriteSlot != slot)
            {
                pendingOverwriteSlot = slot;
                ToastUI.Show($"Slot {slot + 1} has a save. Click again to overwrite it.");
                return;
            }
            GameManager.Instance.BeginNewGameSetup(slot);
        }
        else
        {
            if (GameManager.Instance.LoadGame(slot)) ShowPanel(levelSelectPanel);
            else ToastUI.Show("That save couldn't be loaded.");
        }
    }

    public void OnDeleteSlot(int slot)
    {
        SaveSystem.Delete(slot);
        RefreshSlots();
        ToastUI.Show($"Slot {slot + 1} deleted.");
    }

    private void RefreshSlots()
    {
        foreach (SaveSlotUI slot in slots)
        {
            slot.Refresh(choosingForNewGame);
        }
    }
}
