using TMPro;
using UnityEngine;

// One per level scene. Plays the intro, runs the optional time limit, and shows the
// Level Complete / Level Failed panels. Hook the panel buttons to the On...Button methods.
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Level Info")]
    [Tooltip("0 = Level 1. Must match the order in GameManager.levelScenes.")]
    [SerializeField] private int levelIndex = 0;
    [SerializeField] private string levelTitle = "Level 1: First Glance";
    [SerializeField, TextArea] private string objective = "Get {crush} to notice you. Reach the heart line, then introduce yourself.";
    [SerializeField] private DialogueData introDialogue;
    [SerializeField] private AudioClip levelMusic;

    [Header("Challenge: Time Limit (optional)")]
    [SerializeField] private bool useTimeLimit = false;
    [SerializeField] private float timeLimitSeconds = 180f;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private float warningTime = 30f;
    [SerializeField] private Color warningColor = new Color(1f, 0.35f, 0.35f);

    [Header("HUD")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI objectiveText;

    [Header("End Panels")]
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private TextMeshProUGUI completeSummaryText;
    [SerializeField] private GameObject levelFailedPanel;
    [SerializeField] private TextMeshProUGUI failedReasonText;
    [SerializeField] private AudioClip completeSfx;
    [SerializeField] private AudioClip failSfx;

    public bool IsLevelOver { get; private set; }
    public int LevelIndex => levelIndex;

    private float timeRemaining;
    private bool timerRunning;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        if (levelCompletePanel != null) levelCompletePanel.SetActive(false);
        if (levelFailedPanel != null) levelFailedPanel.SetActive(false);
        if (titleText != null) titleText.text = levelTitle;
        if (objectiveText != null) objectiveText.text = GameManager.Format(objective);
        if (timerText != null) timerText.gameObject.SetActive(useTimeLimit);

        AudioManager.PlayMusic(levelMusic);
        timeRemaining = timeLimitSeconds;
        UpdateTimerText();

        if (introDialogue != null && DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(introDialogue, BeginLevel);
        }
        else
        {
            BeginLevel();
        }
    }

    private void BeginLevel()
    {
        timerRunning = useTimeLimit;
        Debug.Log($"{levelTitle} started.");
    }

    void Update()
    {
        if (!timerRunning || IsLevelOver) return;

        // The clock stops during conversations and minigames so they never feel unfair.
        bool inDialogue = DialogueManager.Instance != null && DialogueManager.Instance.IsOpen;
        if (inDialogue || MinigameBase.AnyRunning) return;

        timeRemaining -= Time.deltaTime;
        UpdateTimerText();

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            FailLevel(GameManager.Format("Time's up! {crush} had to leave."));
        }
    }

    private void UpdateTimerText()
    {
        if (timerText == null || !useTimeLimit) return;

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";   // same format as AOL-HD's GameOverControl
        timerText.color = timeRemaining <= warningTime ? warningColor : Color.white;
    }

    public void CompleteLevel()
    {
        if (IsLevelOver) return;
        IsLevelOver = true;
        timerRunning = false;

        int attraction = AttractionMeter.Instance != null ? AttractionMeter.Instance.Current : 0;
        if (GameManager.Instance != null) GameManager.Instance.CompleteLevel(levelIndex, attraction);

        AudioManager.PlaySFX(completeSfx);
        LockPlayer();

        if (levelCompletePanel != null) levelCompletePanel.SetActive(true);
        if (completeSummaryText != null)
        {
            string time = useTimeLimit ? $"\nTime left: {Mathf.FloorToInt(timeRemaining / 60f):00}:{Mathf.FloorToInt(timeRemaining % 60f):00}" : "";
            completeSummaryText.text = GameManager.Format($"{levelTitle} complete!\n{{crush}}'s attraction: {attraction}{time}");
        }
    }

    public void FailLevel(string reason)
    {
        if (IsLevelOver) return;
        IsLevelOver = true;
        timerRunning = false;

        AudioManager.PlaySFX(failSfx);
        LockPlayer();

        if (levelFailedPanel != null) levelFailedPanel.SetActive(true);
        if (failedReasonText != null) failedReasonText.text = reason;
    }

    private void LockPlayer()
    {
        PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();
        if (movement != null) movement.DisableMovement();
    }

    // ---------- Buttons ----------

    public void OnNextLevelButton()
    {
        if (GameManager.Instance != null) GameManager.Instance.LoadLevel(levelIndex + 1);
    }

    public void OnRetryButton()
    {
        if (GameManager.Instance != null) GameManager.Instance.ReloadCurrentScene();
    }

    public void OnMainMenuButton()
    {
        if (GameManager.Instance != null) GameManager.Instance.GoToMainMenu();
    }
}
