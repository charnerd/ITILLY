using System;

// Everything that gets written to a save slot.
// JsonUtility only serializes public fields (or [SerializeField] private ones), so keep these public.
[Serializable]
public class SaveData
{
    public string playerName = "You";
    public string crushName = "Maya";
    public bool playerIsMale = true;
    public bool crushIsMale = false;

    public int currentLevel = 0;          // level the player will "Continue" into (0-based)
    public int highestLevelUnlocked = 0;  // highest level they can pick in Level Select (0-based)
    public int[] bestAttraction = new int[0];
    public bool gameCompleted = false;

    public float totalPlayTime = 0f;      // seconds
    public string lastSaved = "";

    public static SaveData CreateDefault(int levelCount)
    {
        SaveData data = new SaveData();
        data.EnsureLevelCount(levelCount);
        return data;
    }

    // Keeps old saves working if you add more levels later.
    public void EnsureLevelCount(int levelCount)
    {
        if (bestAttraction == null) bestAttraction = new int[0];
        if (bestAttraction.Length >= levelCount) return;

        int[] resized = new int[levelCount];
        Array.Copy(bestAttraction, resized, bestAttraction.Length);
        bestAttraction = resized;
    }
}
