using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueEntry
{
    [Header("Speaker Information")]
    public string speakerName;
    public Sprite[] speakerPortrait;

    [Header("Dialogue Content")]
    [TextArea(3, 10)]
    public string dialogueText;

    [Header("Audio")]
    public AudioClip voiceClip;

    [Header("Conversation Flow")]
    public List<DialogueResponse> responses = new List<DialogueResponse>();

    // For linear dialogue without choices
    public DialogueEntry nextDialogue;

    [Header("Events")]
    public bool endsConversation = false;
    public string eventToTrigger; // Quest completion, item giving, etc.

    public bool IsLinearDialogue()
    {
        return responses.Count == 0 && nextDialogue != null;
    }

    public bool HasChoices()
    {
        return responses.Count > 0;
    }
}

[System.Serializable]
public class DialogueResponse
{
    [TextArea(2, 5)]
    public string responseText;
    public DialogueEntry nextDialogue;
    
    // Optional conditions for displaying this response
    public bool requiresQuest = false;
    public string requiredQuestID;

    public bool requiresItem = false;
    public string requiredItemID;

    public bool MeetsConditions()
    {
        return true;
    }
}