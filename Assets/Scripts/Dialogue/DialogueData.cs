using System;
using UnityEngine;

// A conversation, made in the Project window: Right-click > Create > Like Like Love > Dialogue.
//
// How flow works:
//   - Nodes play in list order by default.
//   - nextNode / choice.nextNode = 0 or -1 means "the node right after this one". Any higher number jumps to that index.
//   - Tick endsDialogue on the last node of each branch.
//
// Text tokens: {player} {crush} {they} {them} {their} {They} {partner}
[CreateAssetMenu(fileName = "NewDialogue", menuName = "Like Like Love/Dialogue")]
public class DialogueData : ScriptableObject
{
    public DialogueNode[] nodes;
}

public enum Speaker
{
    Player,
    Crush,
    Narrator,
    Other
}

[Serializable]
public class DialogueNode
{
    public Speaker speaker = Speaker.Crush;
    [Tooltip("Only used when speaker is Other (e.g. 'Librarian', 'Waiter').")]
    public string otherSpeakerName;
    public Sprite otherPortrait;

    [TextArea(2, 5)]
    public string text;

    [Tooltip("Applied when this line is shown. Good for reactions to a choice.")]
    public int attractionChange;

    [Tooltip("Leave empty for a normal line. Up to 3 choices.")]
    public DialogueChoice[] choices;

    public int nextNode = -1;
    public bool endsDialogue;
}

[Serializable]
public class DialogueChoice
{
    public string text;
    public int attractionChange;
    public int nextNode = -1;
}
