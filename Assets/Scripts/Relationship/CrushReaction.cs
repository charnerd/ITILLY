using System.Collections;
using UnityEngine;

// Pops an emote bubble above the crush when attraction changes.
// Setup: make a child object above the crush's head with a SpriteRenderer (sorting order above the crush)
// and drag it into emoteRenderer.
public class CrushReaction : MonoBehaviour
{
    [SerializeField] private SpriteRenderer emoteRenderer;

    [Header("Emote Sprites")]
    [SerializeField] private Sprite smallHeart;   // +1 to +9
    [SerializeField] private Sprite bigHeart;     // +10 or more
    [SerializeField] private Sprite sweatDrop;    // -1 to -9
    [SerializeField] private Sprite angryMark;    // -10 or less

    [Header("Animation")]
    [SerializeField] private float showDuration = 1.2f;
    [SerializeField] private float bobHeight = 0.2f;
    [SerializeField] private float bobSpeed = 6f;

    private Vector3 basePosition;
    private Coroutine routine;

    void Awake()
    {
        if (emoteRenderer != null)
        {
            basePosition = emoteRenderer.transform.localPosition;
            emoteRenderer.enabled = false;
        }
    }

    public void React(int amount)
    {
        if (emoteRenderer == null || amount == 0) return;

        Sprite sprite;
        if (amount >= 10) sprite = bigHeart;
        else if (amount > 0) sprite = smallHeart;
        else if (amount <= -10) sprite = angryMark;
        else sprite = sweatDrop;

        if (sprite == null) return;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(ShowEmote(sprite));
    }

    private IEnumerator ShowEmote(Sprite sprite)
    {
        emoteRenderer.sprite = sprite;
        emoteRenderer.enabled = true;

        float t = 0f;
        while (t < showDuration)
        {
            t += Time.deltaTime;
            emoteRenderer.transform.localPosition = basePosition + Vector3.up * (Mathf.Sin(t * bobSpeed) * bobHeight);

            // Fade out over the last 30% of the duration.
            float fadeStart = showDuration * 0.7f;
            float alpha = t < fadeStart ? 1f : 1f - (t - fadeStart) / (showDuration - fadeStart);
            emoteRenderer.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }

        emoteRenderer.enabled = false;
        emoteRenderer.transform.localPosition = basePosition;
        routine = null;
    }
}
