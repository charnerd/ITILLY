using System;
using System.IO;
using UnityEngine;

// Reads/writes save slots as JSON files in Application.persistentDataPath.
// Windows: %USERPROFILE%/AppData/LocalLow/<Company>/<Product>/
public static class SaveSystem
{
    public const int SlotCount = 3;

    private static string GetPath(int slot)
    {
        return Path.Combine(Application.persistentDataPath, $"save_slot_{slot}.json");
    }

    public static void Save(int slot, SaveData data)
    {
        if (slot < 0 || slot >= SlotCount || data == null) return;

        data.lastSaved = DateTime.Now.ToString("MMM d, yyyy h:mm tt");
        string json = JsonUtility.ToJson(data, true);

        try
        {
            File.WriteAllText(GetPath(slot), json);
            Debug.Log($"Saved slot {slot} to {GetPath(slot)}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Save failed for slot {slot}: {e.Message}");
        }
    }

    public static SaveData Load(int slot)
    {
        if (!HasSave(slot)) return null;

        try
        {
            string json = File.ReadAllText(GetPath(slot));
            return JsonUtility.FromJson<SaveData>(json);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Could not read slot {slot}: {e.Message}");
            return null;
        }
    }

    public static bool HasSave(int slot)
    {
        return slot >= 0 && slot < SlotCount && File.Exists(GetPath(slot));
    }

    public static bool AnySaveExists()
    {
        for (int i = 0; i < SlotCount; i++)
        {
            if (HasSave(i)) return true;
        }
        return false;
    }

    public static void Delete(int slot)
    {
        if (HasSave(slot)) File.Delete(GetPath(slot));
    }

    // Returns -1 if there are no saves.
    public static int GetMostRecentSlot()
    {
        int best = -1;
        DateTime newest = DateTime.MinValue;

        for (int i = 0; i < SlotCount; i++)
        {
            if (!HasSave(i)) continue;

            DateTime written = File.GetLastWriteTime(GetPath(i));
            if (written > newest)
            {
                newest = written;
                best = i;
            }
        }
        return best;
    }
}
