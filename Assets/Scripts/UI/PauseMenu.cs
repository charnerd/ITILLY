using UnityEngine;

// Esc to pause in any level. Hook the panel's buttons to the On...Button methods.
public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; set; }

    [SerializeField] private GameObject pausePanel;
    [SerializeField] private KeyCode pauseKey = KeyCode.Escape;

    void Start()
    {
        IsPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void Update()
    {
        if (!Input.GetKeyDown(pauseKey)) return;
        if (LevelManager.Instance != null && LevelManager.Instance.IsLevelOver) return;

        if (IsPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    // ---------- Buttons ----------

    public void OnResumeButton()
    {
        Resume();
    }

    public void OnSaveButton()
    {
        if (GameManager.Instance == null) return;

        if (GameManager.Instance.ActiveSlot < 0)
        {
            ToastUI.Show("Testing mode: start from the Main Menu to save.");
            return;
        }
        GameManager.Instance.SaveGame();
        ToastUI.Show("Game saved!");
    }

    public void OnRestartButton()
    {
        if (GameManager.Instance != null) GameManager.Instance.ReloadCurrentScene();
    }

    public void OnMainMenuButton()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveGame();
            GameManager.Instance.GoToMainMenu();
        }
    }

    void OnDestroy()
    {
        // Never leave the game frozen if the scene changes while paused.
        IsPaused = false;
        Time.timeScale = 1f;
    }
}
