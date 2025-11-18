using HeneGames.DialogueSystem; // <-- We use your dialogue system's namespace
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractableNPC : Interactable
{
    [Header("Quest")]
    [Tooltip("The quest this NPC will give.")]
    public QuestData quest;

    [Header("Dialogue References")]
    [Tooltip("The DialogueManager component for the 'Start Quest' dialogue.")]
    public DialogueManager questDialogue;

    [Tooltip("The DialogueManager component for the 'Quest Complete' dialogue.")]
    public DialogueManager completeDialogue;

    [Tooltip("The DialogueManager component for after the quest is done.")]
    public DialogueManager afterDialogue;

    // The current state of the quest
    private QuestState currentState = QuestState.NotStarted;
    private enum QuestState
    {
        NotStarted,
        InProgress,
        Completed
    }

    private Animator animator;
    private Inventory playerInventory; // We'll store this

    public override void Start()
    {
        base.Start();
        animator = GetComponent<Animator>();

        // --- FIX C (ITEM NOT REMOVED): AUTOMATIC EVENT LISTENING ---
        // This stops you from having to hook it up in the Inspector.
        if (questDialogue != null)
        {
            questDialogue.endDialogueEvent.AddListener(OnQuestDialogueEnd);
        }
        if (completeDialogue != null)
        {
            completeDialogue.endDialogueEvent.AddListener(OnQuestCompleteDialogueEnd);
        }
    }

    private void OnDestroy()
    {
        // Clean up the listeners
        if (questDialogue != null)
        {
            questDialogue.endDialogueEvent.RemoveListener(OnQuestDialogueEnd);
        }
        if (completeDialogue != null)
        {
            completeDialogue.endDialogueEvent.RemoveListener(OnQuestCompleteDialogueEnd);
        }
    }

    // --- FIX A (STUCK ON WALK-AWAY): Override TargetOff ---
    public override void TargetOff()
    {
        base.TargetOff(); // This hides the "[E] Speak" text

        // Manually stop all associated dialogues
        if (questDialogue != null) questDialogue.StopDialogue();
        if (completeDialogue != null) completeDialogue.StopDialogue();
        if (afterDialogue != null) afterDialogue.StopDialogue();
    }

    protected override void Interaction(Interactor interactor)
    {
        // --- FIX B (STUCK ON LAST SENTENCE): INPUT COLLISION GUARD ---
        // Check if any of our dialogues are already active
        if ((questDialogue != null && questDialogue.IsDialogueActive()) ||
            (completeDialogue != null && completeDialogue.IsDialogueActive()) ||
            (afterDialogue != null && afterDialogue.IsDialogueActive()))
        {
            // If a dialogue is active, the "E" press was for the
            // dialogue system. Do NOT start a new interaction.
            return;
        }
        // --- END FIX B ---

        base.Interaction(interactor);

        playerInventory = interactor.GetComponent<Inventory>();
        if (playerInventory == null)
        {
            Debug.LogError("Player is missing Inventory script!");
            return;
        }

        // --- QUEST LOGIC ---
        switch (currentState)
        {
            case QuestState.NotStarted:
                questDialogue.StartDialogue();
                animator.SetTrigger("Wave");
                break;

            case QuestState.InProgress:

                // --- FIX B-2 (QUEST LOGIC): ADDED DEBUGGING ---
                int itemsHeld = playerInventory.GetItemCount(quest.requiredItem);

                // --- CHECK YOUR CONSOLE FOR THIS LOG ---
                Debug.Log("QUEST CHECK: Player has " + itemsHeld + " of " + quest.requiredAmount + " required '" + quest.requiredItem.name + "'.");

                if (itemsHeld >= quest.requiredAmount)
                {
                    Debug.Log("Player has items! Starting completion dialogue.");
                    completeDialogue.StartDialogue();
                }
                else
                {
                    Debug.Log("Player does not have items. Starting 'in-progress' dialogue.");
                    questDialogue.StartDialogue();
                }
                break;
            // --- END FIX B-2 ---

            case QuestState.Completed:
                if (afterDialogue != null)
                {
                    afterDialogue.StartDialogue();
                }
                break;
        }
    }

    // --- PUBLIC METHODS FOR DIALOGUE EVENTS (CALLED AUTOMATICALLY) ---

    public void OnQuestDialogueEnd()
    {
        if (currentState == QuestState.NotStarted)
        {
            currentState = QuestState.InProgress;
            print("Quest Started: " + quest.questName);
        }
    }

    public void OnQuestCompleteDialogueEnd()
    {
        if (currentState == QuestState.InProgress)
        {
            if (playerInventory != null)
            {
                playerInventory.RemoveItem(quest.requiredItem, quest.requiredAmount);
                print("Items removed from inventory!");
            }
            if (quest.rewardItem != null && playerInventory != null)
            {
                playerInventory.AddItem(quest.rewardItem);
            }
            currentState = QuestState.Completed;
            print("Quest Completed: " + quest.questName);
        }
    }
}