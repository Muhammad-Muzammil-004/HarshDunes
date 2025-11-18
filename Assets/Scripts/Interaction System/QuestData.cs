using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A ScriptableObject to define a quest.
/// Create these in your project: Right Click -> Create -> Quest -> Quest Data
/// </summary>
[CreateAssetMenu(fileName = "New Quest", menuName = "Quest/Quest Data")]
public class QuestData : ScriptableObject
{
    [Header("Quest Info")]
    public string questName;

    [Header("Goal")]
    [Tooltip("The item the player needs to collect.")]
    public ItemData requiredItem; // Your ItemData ScriptableObject

    [Tooltip("How many of the item are required.")]
    public int requiredAmount = 1;

    [Header("Reward (Optional)")]
    public ItemData rewardItem;
    public int rewardAmount = 1;
}