using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One per level scene, on the Canvas. Shows a DialogueData conversation with a typewriter effect,
// handles choices (mouse or keys 1-3), applies attraction changes, and locks player movement.
// The scene needs an EventSystem for the choice buttons to be clickable.
public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI speakerNameText;
    [SerializeField] private TextMeshProUGUI bodyText;
    [SerializeField] private Image portraitImage;
    [SerializeField] private GameObject continueIndicator;   // little blinking arrow
    [SerializeField] private Button[] choiceButtons;          // up to 3, each with a TMP text child

    [Header("Portraits")]
    [SerializeField] private Sprite playerBoyPortrait;
    [SerializeField] private Sprite playerGirlPortrait;
    [SerializeField] private Sprite crushBoyPortrait;
    [SerializeField] private Sprite crushGirlPortrait;

    [Header("Typing")]
    [SerializeField] private float charactersPerSecond = 40f;
    [SerializeField] private AudioClip typeBlip;
    [SerializeField] private int blipEveryNCharacters = 3;
    [SerializeField] private KeyCode[] advanceKeys = { KeyCode.E, KeyCode.Space, KeyCode.Return };

    public bool IsOpen { get; private set; }

    private DialogueData current;
    private int nodeIndex;
    private Action onFinished;
    private Coroutine typingRoutine;
    private bool isTyping;
    private bool waitingForChoice;
    private int openedFrame;
    private PlayerMovement playerMovement;

    void Awake()
    {
        Instance = this;

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            int captured = i;   // capture a copy, not the loop variable
            choiceButtons[i].onClick.AddListener(() => SelectChoice(captured));
        }

        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        HideChoices();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void StartDialogue(DialogueData data, Action onComplete = null)
    {
        if (IsOpen || data == null || data.nodes == null || data.nodes.Length == 0)
        {
            onComplete?.Invoke();
            return;
        }

        current = data;
        onFinished = onComplete;
        IsOpen = true;
        openedFrame = Time.frameCount;   // so the E press that opened it doesn't also skip line 1

        playerMovement = FindFirstObjectByType<PlayerMovement>();
        if (playerMovement != null) playerMovement.DisableMovement();

        dialoguePanel.SetActive(true);
        ShowNode(0);
    }

    void Update()
    {
        if (!IsOpen || PauseMenu.IsPaused || Time.frameCount == openedFrame) return;

        if (waitingForChoice)
        {
            for (int i = 0; i < choiceButtons.Length; i++)
            {
                if (choiceButtons[i].gameObject.activeSelf && Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    SelectChoice(i);
                    return;
                }
            }
            return;
        }

        if (AdvancePressed())
        {
            if (isTyping) FinishTyping();
            else Advance();
        }
    }

    private bool AdvancePressed()
    {
        foreach (KeyCode key in advanceKeys)
        {
            if (Input.GetKeyDown(key)) return true;
        }
        return false;
    }

    private void ShowNode(int index)
    {
        if (index < 0 || index >= current.nodes.Length)
        {
            EndDialogue();
            return;
        }

        nodeIndex = index;
        DialogueNode node = current.nodes[index];

        if (node.attractionChange != 0) AttractionMeter.Change(node.attractionChange, $"{current.name} line {index}");

        SetSpeaker(node);
        HideChoices();
        if (continueIndicator != null) continueIndicator.SetActive(false);

        if (typingRoutine != null) StopCoroutine(typingRoutine);
        typingRoutine = StartCoroutine(TypeLine(GameManager.Format(node.text)));
    }

    private void SetSpeaker(DialogueNode node)
    {
        SaveData save = GameManager.Instance != null ? GameManager.Instance.CurrentSave : null;
        string speakerName = "";
        Sprite portrait = null;

        switch (node.speaker)
        {
            case Speaker.Player:
                speakerName = save != null ? save.playerName : "You";
                portrait = (save == null || save.playerIsMale) ? playerBoyPortrait : playerGirlPortrait;
                break;
            case Speaker.Crush:
                speakerName = save != null ? save.crushName : "Crush";
                portrait = (save == null || save.crushIsMale) ? crushBoyPortrait : crushGirlPortrait;
                break;
            case Speaker.Other:
                speakerName = node.otherSpeakerName;
                portrait = node.otherPortrait;
                break;
            case Speaker.Narrator:
                break;
        }

        if (speakerNameText != null) speakerNameText.text = speakerName;
        if (portraitImage != null)
        {
            portraitImage.sprite = portrait;
            portraitImage.enabled = portrait != null;
        }
    }

    private IEnumerator TypeLine(string line)
    {
        isTyping = true;
        bodyText.text = line;
        bodyText.maxVisibleCharacters = 0;
        bodyText.ForceMeshUpdate();

        int total = bodyText.textInfo.characterCount;   // ignores rich-text tags
        float visible = 0f;

        while (visible < total)
        {
            int before = Mathf.FloorToInt(visible);
            visible += charactersPerSecond * Time.deltaTime;
            int after = Mathf.Min(Mathf.FloorToInt(visible), total);
            bodyText.maxVisibleCharacters = after;

            if (typeBlip != null && blipEveryNCharacters > 0 && after / blipEveryNCharacters != before / blipEveryNCharacters)
            {
                AudioManager.PlaySFX(typeBlip, 0.5f);
            }
            yield return null;
        }

        FinishTyping();
    }

    private void FinishTyping()
    {
        if (typingRoutine != null) StopCoroutine(typingRoutine);
        typingRoutine = null;
        isTyping = false;
        bodyText.maxVisibleCharacters = int.MaxValue;

        DialogueNode node = current.nodes[nodeIndex];
        if (node.choices != null && node.choices.Length > 0) ShowChoices(node.choices);
        else if (continueIndicator != null) continueIndicator.SetActive(true);
    }

    private void ShowChoices(DialogueChoice[] choices)
    {
        waitingForChoice = true;

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            bool used = i < choices.Length;
            choiceButtons[i].gameObject.SetActive(used);
            if (!used) continue;

            TextMeshProUGUI label = choiceButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            if (label != null) label.text = $"{i + 1}. {GameManager.Format(choices[i].text)}";
        }
    }

    private void HideChoices()
    {
        waitingForChoice = false;
        foreach (Button b in choiceButtons)
        {
            b.gameObject.SetActive(false);
        }
    }

    private void SelectChoice(int index)
    {
        if (!waitingForChoice) return;

        DialogueChoice[] choices = current.nodes[nodeIndex].choices;
        if (choices == null || index < 0 || index >= choices.Length) return;

        DialogueChoice choice = choices[index];
        if (choice.attractionChange != 0) AttractionMeter.Change(choice.attractionChange, $"choice: {choice.text}");

        HideChoices();
        ShowNode(choice.nextNode > 0 ? choice.nextNode : nodeIndex + 1);   // 0 or -1 = next node
    }

    private void Advance()
    {
        DialogueNode node = current.nodes[nodeIndex];
        if (node.endsDialogue)
        {
            EndDialogue();
            return;
        }
        ShowNode(node.nextNode > 0 ? node.nextNode : nodeIndex + 1);   // 0 or -1 = next node
    }

    private void EndDialogue()
    {
        if (typingRoutine != null) StopCoroutine(typingRoutine);
        HideChoices();
        dialoguePanel.SetActive(false);
        IsOpen = false;
        current = null;

        if (playerMovement != null) playerMovement.EnableMovement();

        Action callback = onFinished;
        onFinished = null;
        callback?.Invoke();
    }
}
