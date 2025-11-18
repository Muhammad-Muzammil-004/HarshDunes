using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HeneGames.DialogueSystem; // <-- Your dialogue namespace

/// <summary>
/// This is the "Quest Brain" that lives on the SAME object as the DialogueManager.
/// It uses the DialogueManager's events to run all quest logic.
/// </summary>
[RequireComponent(typeof(DialogueManager))]
public class QuestHandler : MonoBehaviour
{
    [Header("Quest Data")]
    public QuestData quest;

    [Header("References")]
    [Tooltip("The player's Inventory script. Drag the Player here.")]
    public Inventory playerInventory;

    [Header("Dialogue Sentences")]
    [Tooltip("The sentences to play when the quest is in progress.")]
    public List<NPC_Centence> inProgressSentences;

    [Tooltip("The sentences to play when the player has the items.")]
    public List<NPC_Centence> completionSentences;

    [Tooltip("The sentences to play after the quest is finished.")]
    public List<NPC_Centence> afterCompletionSentences;

    // The DialogueManager we are attached to
    private DialogueManager dialogueManager;

    // The current state of the quest
    private QuestState currentState = QuestState.NotStarted;
    private enum QuestState
    {
        NotStarted,
        InProgress,
        Completed
    }

    void Awake()
    {
        // Get the DialogueManager that is on this same GameObject
        dialogueManager = GetComponent<DialogueManager>();

        // --- This is the key: We hook our functions into the events ---
        dialogueManager.startDialogueEvent.AddListener(OnDialogueStart);
        dialogueManager.endDialogueEvent.AddListener(OnDialogueEnd);

        // Set the starting dialogue
        inProgressSentences = dialogueManager.sentences;
    }

    /// <summary>
    /// This is called by the 'startDialogueEvent' *before* the dialogue plays.
    /// It checks the quest state and swaps the sentences.
    /// </summary>
    public void OnDialogueStart()
    {
        if (playerInventory == null)
        {
            Debug.LogError("QuestHandler: Player Inventory is not assigned!");
            return;
        }

        switch (currentState)
        {
            case QuestState.NotStarted:
                // We are about to start the "quest" dialogue.
                // This is correct, so we let it play.
                dialogueManager.sentences = inProgressSentences;
                break;

            case QuestState.InProgress:
                int itemsHeld = playerInventory.GetItemCount(quest.requiredItem);

                // Check if player has the items
                if (itemsHeld >= quest.requiredAmount)
                {
                    // Player has the items! Swap to the completion sentences.
                    dialogueManager.sentences = completionSentences;
                }
                else
                {
                    // Player doesn't have items. Use the in-progress sentences.
                    dialogueManager.sentences = inProgressSentences;
                }
                break;

            case QuestState.Completed:
                // Quest is done. Use the "after" sentences.
                dialogueManager.sentences = afterCompletionSentences;
                break;
        }
    }

    /// <summary>
    /// This is called by the 'endDialogueEvent' *after* the dialogue finishes.
    /// We use this to update the quest state.
    /// </summary>
    public void OnDialogueEnd()
    {
        if (currentState == QuestState.NotStarted)
        {
            currentState = QuestState.InProgress;
            print("Quest Started: " + quest.questName);
        }
        else if (currentState == QuestState.InProgress)
        {
            // Check if they *had* the items when this dialogue ended
            if (playerInventory.GetItemCount(quest.requiredItem) >= quest.requiredAmount)
            {
                // This means they just finished the COMPLETION dialogue

                // 1. Take items
                playerInventory.RemoveItem(quest.requiredItem, quest.requiredAmount);
                print("Quest items removed!");

                // 2. Give reward
                if (quest.rewardItem != null)
                {
                    playerInventory.AddItem(quest.rewardItem);
                }

                // 3. Update state
                currentState = QuestState.Completed;
                print("Quest Completed: " + quest.questName);
            }
        }
    }
}