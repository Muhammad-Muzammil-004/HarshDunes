using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// NOTE: This is the hotbar-based inventory you are using
public class Inventory : MonoBehaviour
{
    [Header("Hotbar Settings")]
    [Tooltip("The number of slots in the hotbar. This MUST match your UI.")]
    public int hotbarSize = 9;

    [Tooltip("A list of all items the player is carrying. This will be managed by the script.")]
    public List<ItemData> hotbarItems;

    // The currently selected slot index (0 to 8)
    public int selectedSlotIndex { get; private set; } = 0;

    // Events to send data to the UI manager
    public static event System.Action<List<ItemData>, int> OnHotbarChanged;

    // Input Actions
    private InputAction consumeAction;
    private InputAction nextSlotAction;
    private InputAction prevSlotAction;

    void Start()
    {
        // Initialize the hotbar with empty slots
        hotbarItems = new List<ItemData>(hotbarSize);
        for (int i = 0; i < hotbarSize; i++)
        {
            hotbarItems.Add(null);
        }

        // Get Input Actions
        PlayerInput playerInput = GetComponent<PlayerInput>();
        consumeAction = playerInput.actions["Consume"];
        nextSlotAction = playerInput.actions["NextSlot"];
        prevSlotAction = playerInput.actions["PreviousSlot"];

        // Subscribe to input events
        if (consumeAction != null) consumeAction.performed += ConsumeItem;
        if (nextSlotAction != null) nextSlotAction.performed += SelectNextSlot;
        if (prevSlotAction != null) prevSlotAction.performed += SelectPreviousSlot;

        // Immediately update the UI to show the empty bar
        UpdateHotbar();
    }

    private void OnDestroy()
    {
        // Unsubscribe
        if (consumeAction != null) consumeAction.performed -= ConsumeItem;
        if (nextSlotAction != null) nextSlotAction.performed -= SelectNextSlot;
        if (prevSlotAction != null) prevSlotAction.performed -= SelectPreviousSlot;
    }

    /// <summary>
    /// Adds an item to the first available slot in the hotbar.
    /// </summary>
    public void AddItem(ItemData itemData)
    {
        // Find the first empty slot
        for (int i = 0; i < hotbarSize; i++)
        {
            if (hotbarItems[i] == null)
            {
                hotbarItems[i] = itemData;
                print("Added " + itemData.itemName + " to slot " + i);
                UpdateHotbar();
                return;
            }
        }

        print("Hotbar is full. Cannot pick up " + itemData.itemName);
    }

    private void SelectNextSlot(InputAction.CallbackContext context)
    {
        selectedSlotIndex++;
        if (selectedSlotIndex >= hotbarSize)
        {
            selectedSlotIndex = 0; // Wrap around
        }
        UpdateHotbar();
    }

    private void SelectPreviousSlot(InputAction.CallbackContext context)
    {
        selectedSlotIndex--;
        if (selectedSlotIndex < 0)
        {
            selectedSlotIndex = hotbarSize - 1; // Wrap around
        }
        UpdateHotbar();
    }

    private void ConsumeItem(InputAction.CallbackContext context)
    {
        ItemData itemToConsume = hotbarItems[selectedSlotIndex];

        if (itemToConsume != null && itemToConsume.isConsumable)
        {
            if (HealthSystem.Instance != null)
            {
                HealthSystem.Instance.RestoreMana(itemToConsume.manaToRestore);
                HealthSystem.Instance.HealDamage(itemToConsume.healthToRestore);
                print("Consumed: " + itemToConsume.itemName);
            }
            hotbarItems[selectedSlotIndex] = null;
            UpdateHotbar();
        }
        else if (itemToConsume != null)
        {
            print("Cannot consume " + itemToConsume.itemName);
        }
        else
        {
            print("Selected slot is empty.");
        }
    }

    private void UpdateHotbar()
    {
        OnHotbarChanged?.Invoke(hotbarItems, selectedSlotIndex);
    }

    // --- NEW QUEST METHODS ---

    /// <summary>
    /// Counts how many of a specific item are in the inventory.
    /// </summary>
    public int GetItemCount(ItemData item)
    {
        // Counts how many of a specific ItemData are in the hotbar
        return hotbarItems.Count(slotItem => slotItem == item);
    }

    /// <summary>
    /// Removes a specific amount of an item from the inventory.
    /// </summary>
    public void RemoveItem(ItemData item, int amount)
    {
        int removedCount = 0;
        for (int i = 0; i < hotbarItems.Count; i++)
        {
            if (removedCount >= amount)
                break; // We've removed enough

            if (hotbarItems[i] == item)
            {
                hotbarItems[i] = null; // Remove the item from the slot
                removedCount++;
            }
        }
        UpdateHotbar(); // Update the UI
    }

    // --- END NEW METHODS ---
}