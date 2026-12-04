using TMPro;
using UnityEngine;

// Ending scene: a short wrap-up after Level 4 (or Level 5 if you build the stretch level).
public class EndingController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI summaryText;
    [SerializeField] private AudioClip endingMusic;
    [SerializeField, TextArea] private string endingLine = "{player} and {crush} made it official. Like like... became love.";

    void Start()
    {
        AudioManager.PlayMusic(endingMusic);
        if (GameManager.Instance == null) return;

        SaveData save = GameManager.Instance.CurrentSave;
        if (titleText != null) titleText.text = $"{save.playerName} + {save.crushName}";

        int total = 0;
        foreach (int best in save.bestAttraction)
        {
            total += best;
        }

        int minutes = Mathf.FloorToInt(save.totalPlayTime / 60f);
        if (summaryText != null)
        {
            summaryText.text = $"{GameManager.Format(endingLine)}\n\nTotal attraction: {total}\nPlay time: {minutes} min";
        }
    }

    public void OnMainMenuButton()
    {
        GameManager.Instance.GoToMainMenu();
    }
}
