using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One per level scene. The core number of the game: how into you the crush is right now.
// UI setup: a Slider (Interactable off, no handle) for the bar, plus an optional
// thin Image as the threshold marker, placed as a child of the slider.
public class AttractionMeter : MonoBehaviour
{
    public static AttractionMeter Instance { get; private set; }

    [Header("Attraction Settings")]
    [SerializeField] private int startingAttraction = 10;
    [SerializeField] private int maxAttraction = 100;
    [SerializeField] private int requiredAttraction = 40;   // L1 40, L2 55, L3 70, L4 80

    [Header("UI")]
    [SerializeField] private Slider meterSlider;
    [SerializeField] private Image fillImage;
    [SerializeField] private Gradient fillGradient;          // e.g. grey -> pink -> red
    [SerializeField] private RectTransform thresholdMarker;
    [SerializeField] private TextMeshProUGUI valueText;
    [SerializeField] private float fillAnimationSpeed = 60f;  // points per second

    [Header("Feedback")]
    [SerializeField] private CrushReaction crushReaction;
    [SerializeField] private AudioClip gainSfx;
    [SerializeField] private AudioClip lossSfx;
    [SerializeField] private AudioClip goalReachedSfx;
    [SerializeField] private string goalReachedMessage = "{crush} is really into you! Talk to {them} when you're ready.";

    public int Current { get; private set; }
    public int Max => maxAttraction;
    public int Required => requiredAttraction;
    public bool GoalReached => Current >= requiredAttraction;

    public event Action<int, int> OnAttractionChanged;   // (newValue, delta)
    public event Action OnGoalReached;

    private float displayedValue;
    private bool goalAnnounced;

    void Awake()
    {
        Instance = this;
        Current = Mathf.Clamp(startingAttraction, 0, maxAttraction);
        displayedValue = Current;
    }

    void Start()
    {
        if (meterSlider != null)
        {
            meterSlider.minValue = 0;
            meterSlider.maxValue = maxAttraction;
            meterSlider.interactable = false;
        }

        if (thresholdMarker != null)
        {
            float x = (float)requiredAttraction / maxAttraction;
            thresholdMarker.anchorMin = new Vector2(x, thresholdMarker.anchorMin.y);
            thresholdMarker.anchorMax = new Vector2(x, thresholdMarker.anchorMax.y);
            thresholdMarker.anchoredPosition = new Vector2(0f, thresholdMarker.anchoredPosition.y);
        }

        RefreshUI();
    }

    void Update()
    {
        if (!Mathf.Approximately(displayedValue, Current))
        {
            displayedValue = Mathf.MoveTowards(displayedValue, Current, fillAnimationSpeed * Time.deltaTime);
            RefreshUI();
        }
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // Use positive numbers for good moments, negative for awkward ones.
    public void ChangeAttraction(int amount, string reason = null)
    {
        if (amount == 0) return;

        int old = Current;
        Current = Mathf.Clamp(Current + amount, 0, maxAttraction);
        int delta = Current - old;

        Debug.Log($"Attraction {(amount > 0 ? "+" : "")}{amount} ({reason ?? "no reason"}) -> {Current}/{maxAttraction}");

        if (crushReaction != null) crushReaction.React(amount);
        AudioManager.PlaySFX(amount > 0 ? gainSfx : lossSfx);

        OnAttractionChanged?.Invoke(Current, delta);

        if (GoalReached && !goalAnnounced)
        {
            goalAnnounced = true;
            AudioManager.PlaySFX(goalReachedSfx);
            ToastUI.Show(GameManager.Format(goalReachedMessage));
            OnGoalReached?.Invoke();
        }
        else if (!GoalReached)
        {
            goalAnnounced = false;   // dropped back below: announce again next time
        }
    }

    private void RefreshUI()
    {
        if (meterSlider != null) meterSlider.value = displayedValue;
        if (fillImage != null && fillGradient != null) fillImage.color = fillGradient.Evaluate(displayedValue / maxAttraction);
        if (valueText != null) valueText.text = $"{Mathf.RoundToInt(displayedValue)} / {requiredAttraction}";
    }

    // Static shortcut so other scripts don't need a reference.
    public static void Change(int amount, string reason = null)
    {
        if (Instance != null) Instance.ChangeAttraction(amount, reason);
        else Debug.LogWarning("No AttractionMeter in this scene.");
    }
}
