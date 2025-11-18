using HeneGames.DialogueSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This is the "Quest Brain" that lives on the NPC.
/// It holds the quest data and has public functions that the
/// DialogueManager's UnityEvents can call.
/// </summary>
public class QuestNPC : MonoBehaviour
{
    [Header("Quest Data")]
    public QuestData quest;

    [Header("References")]
    [Tooltip("The player's Inventory script.")]
    public Inventory playerInventory;

    [Tooltip("The DialogueManager for 'Quest In Progress'")]
    public DialogueManager questDialogue;

    [Tooltip("The DialogueManager for 'Quest Completion'")]
    public DialogueManager completeDialogue;

    [Tooltip("The DialogueManager for *after* the quest is done")]
    public DialogueManager afterDialogue;

    // The current state of the quest
    private QuestState currentState = QuestState.NotStarted;
    private enum QuestState
    {
        NotStarted,
        InProgress,
        Completed
    }

    private void Start()
    {
        // Set the initial dialogue state
        // This makes sure the correct object is active when the game starts.
        CheckQuestStatus();
    }

    // --- PUBLIC FUNCTIONS TO CALL FROM DIALOGUE EVENTS ---

    /// <summary>
    /// HOOK THIS to the 'Start Dialogue Event' of ALL your dialogue objects
    /// (questDialogue, completeDialogue, afterDialogue).
    /// </summary>
    public void CheckQuestStatus()
    {
        if (playerInventory == null)
        {
            Debug.LogError("QuestNPC: Player Inventory is not assigned!");
            return;
        }

        switch (currentState)
        {
            case QuestState.NotStarted:
                // We are about to start the "quest" dialogue.
                // This is correct, so we let it play.
                questDialogue.gameObject.SetActive(true);
                completeDialogue.gameObject.SetActive(false);
                afterDialogue.gameObject.SetActive(false);
                break;

            case QuestState.InProgress:
                int itemsHeld = playerInventory.GetItemCount(quest.requiredItem);

                // Check if player has the items
                if (itemsHeld >= quest.requiredAmount)
                {
                    // Player has the items!
                    // --- THIS IS THE FIX ---
                    // 1. Stop the dialogue that just started (questDialogue)
                    questDialogue.StopDialogue();

                    // 2. Set the correct objects active
                    questDialogue.gameObject.SetActive(false);
                    completeDialogue.gameObject.SetActive(true);
                    afterDialogue.gameObject.SetActive(false);

                    // 3. FORCE the complete dialogue to start immediately
                    completeDialogue.StartDialogue();
                    // --- END FIX ---
                }
                else
                {
                    // Player doesn't have items.
                    // Keep the "quest" dialogue active.
                    questDialogue.gameObject.SetActive(true);
                    completeDialogue.gameObject.SetActive(false);
                    afterDialogue.gameObject.SetActive(false);
                }
                break;

            case QuestState.Completed:
                // Quest is done.
                // --- THIS IS THE FIX (for this state) ---
                // 1. Stop the dialogue that just started (questDialogue or completeDialogue)
                questDialogue.StopDialogue();
                completeDialogue.StopDialogue();

                // 2. Set the correct objects active
                questDialogue.gameObject.SetActive(false);
                completeDialogue.gameObject.SetActive(false);
                afterDialogue.gameObject.SetActive(true);

                // 3. FORCE the "after" dialogue to start immediately
                afterDialogue.StartDialogue();
                // --- END FIX ---
                break;
        }
    }

    /// <summary>
    // HOOK THIS to the 'End Dialogue Event' of your 'questDialogue'.
    /// </summary>
    public void StartQuest()
    {
        if (currentState == QuestState.NotStarted)
        {
            currentState = QuestState.InProgress;
            print("Quest Started: " + quest.questName);
        }
    }

    /// <summary>
    /// HOOK THIS to the 'End Dialogue Event' of your 'completeDialogue'.
    /// </summary>
    public void CompleteQuest()
    {
        if (currentState != QuestState.InProgress) return;

        if (playerInventory.GetItemCount(quest.requiredItem) >= quest.requiredAmount)
        {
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

            // 4. Immediately update which dialogue is active
            CheckQuestStatus();
        }
    }
}