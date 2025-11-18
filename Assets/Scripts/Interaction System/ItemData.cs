using UnityEngine;
using UnityEngine.UI;

/// <createassetmenu (filename="New Item Data", menuname="Inventory/Item Data")>
/// This is a ScriptableObject that holds all the data for a single item.
/// </createassetmenu>
[CreateAssetMenu(fileName = "New Item Data", menuName = "Inventory/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Info")]
    public string itemName = "New Item";
    [TextArea(4, 10)]
    public string description = "Item Description";
    
    [Tooltip("The icon to display in the inventory UI.")]
    public Sprite icon; // <-- ADD THIS LINE

    [Header("Equippable")]
    [Tooltip("Can this item be equipped to the hand?")]
    public bool isEquippable = false;
    [Tooltip("The prefab of this item as it appears in the player's hand.")]
    public GameObject handPrefab; 

    [Header("Consumable")]
    [Tooltip("Can this item be consumed?")]
    public bool isConsumable = false;
    public float manaToRestore = 0f;
    public float healthToRestore = 0f;

    [Header("Quest Item")]
    [Tooltip("Is this item required for a quest?")]
    public bool isQuestItem = false;
}