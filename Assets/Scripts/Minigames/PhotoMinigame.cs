using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Level 3 (First Date): line up the perfect photo.
// A focus marker slides back and forth along a bar. Press Space (or E) while it's inside the
// sweet zone. 3 shots, and the marker gets faster each shot.
//
// UI setup (inside a panel that starts inactive):
//   Bar         - an Image stretched horizontally (the track)
//   SweetZone   - child Image of Bar (green-ish). Anchors are set by code.
//   Marker      - child Image of Bar (thin vertical line). Anchors are set by code.
//   FlashImage  - full-screen white Image, alpha 0.
public class PhotoMinigame : MinigameBase
{
    [Header("UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private RectTransform sweetZone;
    [SerializeField] private RectTransform marker;
    [SerializeField] private TextMeshProUGUI instructionText;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private TextMeshProUGUI shotsText;
    [SerializeField] private Image flashImage;

    [Header("Difficulty")]
    [SerializeField] private int totalShots = 3;
    [Tooltip("How many bar-lengths the marker travels per second on the first shot.")]
    [SerializeField] private float startSpeed = 0.8f;
    [SerializeField] private float speedIncreasePerShot = 0.35f;
    [Tooltip("Width of the sweet zone as a fraction of the bar (0-1).")]
    [SerializeField] private float sweetZoneWidth = 0.18f;
    [Tooltip("Inner part of the zone that counts as Perfect (fraction of the zone).")]
    [SerializeField] private float perfectPortion = 0.35f;

    [Header("Scoring")]
    [SerializeField] private int perfectPoints = 8;
    [SerializeField] private int goodPoints = 4;
    [SerializeField] private int missPoints = -2;

    [Header("Input & Audio")]
    [SerializeField] private KeyCode snapKey = KeyCode.Space;
    [SerializeField] private AudioClip shutterSfx;
    [SerializeField] private AudioClip perfectSfx;

    private float markerPosition;   // 0..1 along the bar
    private int direction = 1;
    private float currentSpeed;
    private float zoneCenter;
    private int shotsTaken;
    private int totalEarned;
    private bool acceptingInput;

    protected override void OnBegin()
    {
        panel.SetActive(true);
        shotsTaken = 0;
        totalEarned = 0;
        if (resultText != null) resultText.text = "";
        if (instructionText != null) instructionText.text = $"Press {snapKey} when the marker is in the green zone!";
        SetFlash(0f);
        NewShot();
    }

    void Update()
    {
        if (!IsRunning || !acceptingInput || PauseMenu.IsPaused) return;

        markerPosition += direction * currentSpeed * Time.deltaTime;
        if (markerPosition >= 1f) { markerPosition = 1f; direction = -1; }
        if (markerPosition <= 0f) { markerPosition = 0f; direction = 1; }
        SetAnchorsX(marker, markerPosition, markerPosition);

        if (!IsFirstFrame() && (Input.GetKeyDown(snapKey) || Input.GetKeyDown(KeyCode.E)))
        {
            StartCoroutine(TakeShot());
        }
    }

    private void NewShot()
    {
        float half = sweetZoneWidth / 2f;
        zoneCenter = Random.Range(half, 1f - half);
        SetAnchorsX(sweetZone, zoneCenter - half, zoneCenter + half);

        markerPosition = Random.value < 0.5f ? 0f : 1f;
        direction = markerPosition == 0f ? 1 : -1;
        currentSpeed = startSpeed + speedIncreasePerShot * shotsTaken;

        if (shotsText != null) shotsText.text = $"Shot {shotsTaken + 1} / {totalShots}";
        acceptingInput = true;
    }

    private IEnumerator TakeShot()
    {
        acceptingInput = false;
        AudioManager.PlaySFX(shutterSfx);

        float distance = Mathf.Abs(markerPosition - zoneCenter);
        float half = sweetZoneWidth / 2f;

        int points;
        string verdict;
        if (distance <= half * perfectPortion) { points = perfectPoints; verdict = "PERFECT!"; AudioManager.PlaySFX(perfectSfx); }
        else if (distance <= half) { points = goodPoints; verdict = "Nice shot!"; }
        else { points = missPoints; verdict = "Blurry..."; }

        totalEarned += points;
        if (resultText != null) resultText.text = $"{verdict}  ({(points > 0 ? "+" : "")}{points})";

        // Camera flash
        float t = 0f;
        while (t < 0.35f)
        {
            t += Time.deltaTime;
            SetFlash(1f - t / 0.35f);
            yield return null;
        }
        SetFlash(0f);

        yield return new WaitForSeconds(0.6f);
        shotsTaken++;

        if (shotsTaken < totalShots)
        {
            if (resultText != null) resultText.text = "";
            NewShot();
        }
        else
        {
            if (resultText != null) resultText.text = $"Photo album: {(totalEarned > 0 ? "+" : "")}{totalEarned} attraction";
            yield return new WaitForSeconds(1.5f);
            panel.SetActive(false);
            Finish(totalEarned);
        }
    }

    private void SetFlash(float alpha)
    {
        if (flashImage == null) return;
        Color c = flashImage.color;
        c.a = alpha;
        flashImage.color = c;
    }

    // Positions a child of the bar by anchors, so it works at any screen size.
    private static void SetAnchorsX(RectTransform rect, float minX, float maxX)
    {
        if (rect == null) return;
        rect.anchorMin = new Vector2(minX, 0f);
        rect.anchorMax = new Vector2(maxX, 1f);
        rect.offsetMin = new Vector2(minX == maxX ? -2f : 0f, 0f);   // thin marker gets 4px width
        rect.offsetMax = new Vector2(minX == maxX ? 2f : 0f, 0f);
    }
}
