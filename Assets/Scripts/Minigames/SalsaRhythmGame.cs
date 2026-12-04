using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Level 4 (Salsa Night): arrow notes scroll right-to-left toward a hit line, on the beat.
// Press the matching arrow key (or WASD) as each note crosses the line.
//
// UI setup (inside a panel that starts inactive):
//   NoteLane   - a horizontal strip (RectTransform). Notes spawn at its right edge.
//   HitLine    - child Image of NoteLane (thin vertical bar). Placed by code at hitLineX.
//   NotePrefab - an Image prefab (about 64x64) with any arrow sprite; the sprite is swapped per note.
public class SalsaRhythmGame : MinigameBase
{
    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private RectTransform noteLane;
    [SerializeField] private RectTransform hitLine;
    [SerializeField] private Image notePrefab;
    [SerializeField] private float hitLineX = 120f;   // pixels from the lane's left edge
    [SerializeField] private TextMeshProUGUI judgementText;
    [SerializeField] private TextMeshProUGUI comboText;
    [SerializeField] private TextMeshProUGUI countdownText;

    [Header("Arrow Sprites")]
    [SerializeField] private Sprite upArrow;
    [SerializeField] private Sprite downArrow;
    [SerializeField] private Sprite leftArrow;
    [SerializeField] private Sprite rightArrow;

    [Header("Dancers (optional Animator triggers: \"Dance\" and \"Stumble\")")]
    [SerializeField] private Animator playerDancer;
    [SerializeField] private Animator crushDancer;

    [Header("Song")]
    [SerializeField] private AudioClip salsaTrack;
    [SerializeField] private float bpm = 100f;
    [SerializeField] private int noteCount = 24;
    [Tooltip("1 = a note every beat, 2 = every other beat.")]
    [SerializeField] private int beatsPerNote = 1;
    [SerializeField] private float firstNoteDelay = 1f;
    [Tooltip("Seconds a note takes to cross the lane. Lower = harder.")]
    [SerializeField] private float travelTime = 1.6f;

    [Header("Timing Windows (seconds)")]
    [SerializeField] private float perfectWindow = 0.08f;
    [SerializeField] private float goodWindow = 0.18f;

    [Header("Scoring")]
    [SerializeField] private int perfectPoints = 2;
    [SerializeField] private int goodPoints = 1;
    [SerializeField] private int missPoints = -2;
    [SerializeField] private int comboBonusEvery = 8;
    [SerializeField] private int comboBonus = 3;

    [Header("Audio")]
    [SerializeField] private AudioClip missSfx;

    private class Note
    {
        public RectTransform rect;
        public int direction;   // 0 up, 1 down, 2 left, 3 right
        public float hitTime;
        public bool judged;
    }

    private readonly List<Note> notes = new List<Note>();
    private AudioSource songSource;
    private float songTime;
    private bool playing;
    private int combo;
    private int earned;

    void Awake()
    {
        songSource = gameObject.AddComponent<AudioSource>();
        songSource.playOnAwake = false;
    }

    protected override void OnBegin()
    {
        panel.SetActive(true);
        ClearNotes();
        combo = 0;
        earned = 0;
        SetText(judgementText, "");
        SetText(comboText, "");

        if (hitLine != null)
        {
            hitLine.anchorMin = new Vector2(0f, hitLine.anchorMin.y);
            hitLine.anchorMax = new Vector2(0f, hitLine.anchorMax.y);
            hitLine.anchoredPosition = new Vector2(hitLineX, hitLine.anchoredPosition.y);
        }

        StartCoroutine(CountdownThenPlay());
    }

    private IEnumerator CountdownThenPlay()
    {
        string[] steps = { "3", "2", "1", "Dance!" };
        foreach (string step in steps)
        {
            SetText(countdownText, step);
            yield return new WaitForSeconds(60f / bpm);
        }
        SetText(countdownText, "");

        BuildChart();
        songTime = 0f;
        playing = true;

        if (salsaTrack != null)
        {
            AudioManager.StopMusic();
            songSource.clip = salsaTrack;
            songSource.Play();
        }
    }

    private void BuildChart()
    {
        float interval = 60f / bpm * beatsPerNote;
        int lastDirection = -1;

        for (int i = 0; i < noteCount; i++)
        {
            int dir = Random.Range(0, 4);
            if (dir == lastDirection && Random.value < 0.5f) dir = (dir + 1) % 4;   // fewer long repeats
            lastDirection = dir;

            Image img = Instantiate(notePrefab, noteLane);
            img.sprite = GetSprite(dir);
            img.gameObject.SetActive(false);

            RectTransform rect = img.rectTransform;
            rect.anchorMin = new Vector2(0f, 0.5f);
            rect.anchorMax = new Vector2(0f, 0.5f);

            notes.Add(new Note { rect = rect, direction = dir, hitTime = firstNoteDelay + travelTime + i * interval });
        }
    }

    void Update()
    {
        if (!playing || PauseMenu.IsPaused) return;

        songTime += Time.deltaTime;
        float spawnX = noteLane.rect.width;

        foreach (Note note in notes)
        {
            if (note.judged) continue;

            float t = (note.hitTime - songTime) / travelTime;   // 1 = just spawned, 0 = on the line
            if (t <= 1f && !note.rect.gameObject.activeSelf) note.rect.gameObject.SetActive(true);
            note.rect.anchoredPosition = new Vector2(Mathf.LerpUnclamped(hitLineX, spawnX, t), 0f);

            if (songTime > note.hitTime + goodWindow) Judge(note, "Missed step!", missPoints, false);
        }

        int pressed = ReadDirection();
        if (pressed >= 0) HandlePress(pressed);

        if (AllJudged()) StartCoroutine(EndGame());
    }

    private void HandlePress(int pressed)
    {
        Note next = null;
        foreach (Note note in notes)
        {
            if (!note.judged) { next = note; break; }   // notes are in time order
        }
        if (next == null) return;

        float offset = Mathf.Abs(songTime - next.hitTime);
        if (offset > goodWindow) return;   // pressed too early: no penalty, just nothing

        if (pressed != next.direction) Judge(next, "Wrong step!", missPoints, false);
        else if (offset <= perfectWindow) Judge(next, "PERFECT", perfectPoints, true);
        else Judge(next, "Good", goodPoints, true);
    }

    private void Judge(Note note, string label, int points, bool hit)
    {
        note.judged = true;
        Destroy(note.rect.gameObject);

        if (hit)
        {
            combo++;
            if (comboBonusEvery > 0 && combo % comboBonusEvery == 0)
            {
                points += comboBonus;
                label += $"  COMBO x{combo}!";
            }
            Trigger(playerDancer, "Dance");
            Trigger(crushDancer, "Dance");
        }
        else
        {
            combo = 0;
            AudioManager.PlaySFX(missSfx);
            Trigger(playerDancer, "Stumble");
        }

        earned += points;
        SetText(judgementText, label);
        SetText(comboText, combo > 1 ? $"Combo {combo}" : "");
    }

    private IEnumerator EndGame()
    {
        playing = false;
        songSource.Stop();

        SetText(judgementText, $"Dance over! {(earned >= 0 ? "+" : "")}{earned} attraction");
        yield return new WaitForSeconds(2f);

        panel.SetActive(false);
        Finish(earned);
    }

    private bool AllJudged()
    {
        if (notes.Count == 0) return false;
        foreach (Note note in notes)
        {
            if (!note.judged) return false;
        }
        return true;
    }

    private int ReadDirection()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) return 0;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) return 1;
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) return 2;
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) return 3;
        return -1;
    }

    private Sprite GetSprite(int direction)
    {
        switch (direction)
        {
            case 0: return upArrow;
            case 1: return downArrow;
            case 2: return leftArrow;
            default: return rightArrow;
        }
    }

    private void ClearNotes()
    {
        foreach (Note note in notes)
        {
            if (note.rect != null) Destroy(note.rect.gameObject);
        }
        notes.Clear();
    }

    private static void Trigger(Animator animator, string trigger)
    {
        if (animator != null) animator.SetTrigger(trigger);
    }

    private static void SetText(TextMeshProUGUI label, string value)
    {
        if (label != null) label.text = value;
    }
}
