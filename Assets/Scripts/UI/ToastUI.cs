using System.Collections;
using TMPro;
using UnityEngine;

// Short pop-up messages ("Maya laughed! (+5)"). One per scene, on the Canvas.
// Setup: a panel with a CanvasGroup + a TextMeshProUGUI child. Leave it active; alpha starts at 0.
public class ToastUI : MonoBehaviour
{
    public static ToastUI Instance { get; private set; }

    [SerializeField] private CanvasGroup group;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private float showSeconds = 2f;
    [SerializeField] private float fadeSeconds = 0.4f;

    private Coroutine routine;

    void Awake()
    {
        Instance = this;
        if (group != null) group.alpha = 0f;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public static void Show(string message)
    {
        if (Instance == null)
        {
            Debug.Log($"[Toast] {message}");
            return;
        }
        Instance.Display(message);
    }

    private void Display(string message)
    {
        if (messageText != null) messageText.text = message;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(ShowRoutine());
    }

    // Uses unscaled time so it still works while the game is paused.
    private IEnumerator ShowRoutine()
    {
        group.alpha = 1f;
        yield return new WaitForSecondsRealtime(showSeconds);

        float t = 0f;
        while (t < fadeSeconds)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = 1f - t / fadeSeconds;
            yield return null;
        }
        group.alpha = 0f;
        routine = null;
    }
}
