using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shown after loading a save. Continue goes to the next unfinished level; the level buttons
// replay any unlocked level (to raise the best attraction score).
public class LevelSelectController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI headerText;
    [SerializeField] private Button continueButton;
    [Tooltip("Index 0 = Level 1. Each button needs a TMP text child.")]
    [SerializeField] private Button[] levelButtons;
    [SerializeField] private string[] levelNames = { "First Glance", "Study Buddies", "First Date", "Salsa Night" };

    void Awake()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int captured = i;
            levelButtons[i].onClick.AddListener(() => GameManager.Instance.LoadLevel(captured));
        }

        if (continueButton != null)
        {
            continueButton.onClick.AddListener(() => GameManager.Instance.LoadLevel(GameManager.Instance.CurrentSave.currentLevel));
        }
    }

    void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (GameManager.Instance == null) return;
        SaveData save = GameManager.Instance.CurrentSave;
        save.EnsureLevelCount(levelButtons.Length);

        if (headerText != null) headerText.text = $"{save.playerName} & {save.crushName}";

        for (int i = 0; i < levelButtons.Length; i++)
        {
            bool unlocked = i <= save.highestLevelUnlocked;
            levelButtons[i].interactable = unlocked;

            TextMeshProUGUI label = levelButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            if (label == null) continue;

            string levelName = i < levelNames.Length ? levelNames[i] : $"Level {i + 1}";
            string best = save.bestAttraction[i] > 0 ? $"  (best {save.bestAttraction[i]})" : "";
            label.text = unlocked ? $"{i + 1}. {levelName}{best}" : $"{i + 1}. Locked";
        }

        if (continueButton != null)
        {
            TextMeshProUGUI label = continueButton.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null) label.text = save.gameCompleted ? "Replay Finale" : $"Continue (Level {save.currentLevel + 1})";
        }
    }
}
