using UnityEngine;
using UnityEngine.SceneManagement;

// Persists between scenes. Holds the active save slot, the player's choices, and scene flow.
// You do NOT need to put this in a scene: it creates itself before the first scene loads,
// so you can press Play on any level scene and it still works (with a default, unsaved profile).
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Scene Names (must match File > Build Profiles > Scene List)")]
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private string characterSelectScene = "CharacterSelect";
    [SerializeField] private string endingScene = "Ending";
    [SerializeField] private string[] levelScenes =
    {
        "Level1_FirstGlance",
        "Level2_StudyBuddies",
        "Level3_FirstDate",
        "Level4_SalsaNight"
    };

    public SaveData CurrentSave { get; private set; }
    public int ActiveSlot { get; private set; } = -1;   // -1 = testing / not saving to disk
    public int LevelCount => levelScenes.Length;

    private int pendingNewGameSlot = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;
        GameObject go = new GameObject("GameManager");
        go.AddComponent<GameManager>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        CurrentSave = SaveData.CreateDefault(LevelCount);
    }

    void Update()
    {
        if (CurrentSave != null && Time.timeScale > 0f)
        {
            CurrentSave.totalPlayTime += Time.unscaledDeltaTime;
        }
    }

    // ---------- New game / load / save ----------

    // Called by the main menu after the player picks an empty slot (or confirms an overwrite).
    public void BeginNewGameSetup(int slot)
    {
        pendingNewGameSlot = slot;
        LoadScene(characterSelectScene);
    }

    // Called by Character Select when the player presses Start.
    public void StartNewGame(bool playerIsMale, bool crushIsMale, string playerName, string crushName)
    {
        CurrentSave = SaveData.CreateDefault(LevelCount);
        CurrentSave.playerIsMale = playerIsMale;
        CurrentSave.crushIsMale = crushIsMale;
        CurrentSave.playerName = playerName;
        CurrentSave.crushName = crushName;

        ActiveSlot = pendingNewGameSlot;
        pendingNewGameSlot = -1;

        SaveGame();
        LoadLevel(0);
    }

    public bool LoadGame(int slot)
    {
        SaveData data = SaveSystem.Load(slot);
        if (data == null) return false;

        data.EnsureLevelCount(LevelCount);
        CurrentSave = data;
        ActiveSlot = slot;
        Debug.Log($"Loaded slot {slot}: {data.playerName} & {data.crushName}, level {data.currentLevel + 1}");
        return true;
    }

    public void SaveGame()
    {
        if (ActiveSlot < 0)
        {
            Debug.Log("No active save slot (testing from a level scene), skipping save.");
            return;
        }
        SaveSystem.Save(ActiveSlot, CurrentSave);
    }

    // ---------- Level flow ----------

    public void CompleteLevel(int levelIndex, int finalAttraction)
    {
        CurrentSave.EnsureLevelCount(LevelCount);

        if (levelIndex >= 0 && levelIndex < LevelCount)
        {
            CurrentSave.bestAttraction[levelIndex] = Mathf.Max(CurrentSave.bestAttraction[levelIndex], finalAttraction);
        }

        int next = levelIndex + 1;
        if (next >= LevelCount)
        {
            CurrentSave.gameCompleted = true;
            CurrentSave.currentLevel = LevelCount - 1;
        }
        else
        {
            CurrentSave.highestLevelUnlocked = Mathf.Max(CurrentSave.highestLevelUnlocked, next);
            CurrentSave.currentLevel = Mathf.Max(CurrentSave.currentLevel, next);
        }

        SaveGame();
    }

    public void LoadLevel(int index)
    {
        if (index >= LevelCount)
        {
            if (Application.CanStreamedLevelBeLoaded(endingScene)) LoadScene(endingScene);
            else GoToMainMenu();
            return;
        }

        index = Mathf.Clamp(index, 0, LevelCount - 1);
        LoadScene(levelScenes[index]);
    }

    public void ReloadCurrentScene()
    {
        LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        LoadScene(mainMenuScene);
    }

    private void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        PauseMenu.IsPaused = false;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Scene '{sceneName}' is not in the Build Profile scene list.");
            return;
        }
        SceneManager.LoadScene(sceneName);
    }

    // ---------- Text helpers ----------

    // Replaces {player}, {crush}, {they}, {them}, {their}, {They}, {partner} with the player's choices.
    public string FormatText(string raw)
    {
        if (string.IsNullOrEmpty(raw) || CurrentSave == null) return raw;

        bool male = CurrentSave.crushIsMale;
        return raw
            .Replace("{player}", CurrentSave.playerName)
            .Replace("{crush}", CurrentSave.crushName)
            .Replace("{They}", male ? "He" : "She")
            .Replace("{they}", male ? "he" : "she")
            .Replace("{them}", male ? "him" : "her")
            .Replace("{their}", male ? "his" : "her")
            .Replace("{partner}", male ? "boyfriend" : "girlfriend");
    }

    // Safe to call even if the GameManager somehow doesn't exist.
    public static string Format(string raw)
    {
        return Instance != null ? Instance.FormatText(raw) : raw;
    }
}
