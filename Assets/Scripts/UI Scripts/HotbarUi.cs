using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This manager script lives on your Canvas and controls the Hotbar UI.
/// It listens for events from the Inventory and updates the visual slots.
/// </summary>
public class HotbarUI : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The parent GameObject that holds all the InventorySlot objects.")]
    public Transform slotContainer;

    // A list of all the slot scripts, in order
    private List<InventorySlot> hotbarSlots = new List<InventorySlot>();

    void OnEnable()
    {
        // Subscribe to the event from Inventory.cs
        Inventory.OnHotbarChanged += UpdateHotbarUI;
    }

    void OnDisable()
    {
        // Unsubscribe
        Inventory.OnHotbarChanged -= UpdateHotbarUI;
    }

    void Start()
    {
        // Find all the slots that are children of the container
        // This ensures they are in the correct 0, 1, 2... order
        slotContainer.GetComponentsInChildren<InventorySlot>(true, hotbarSlots);
    }

    /// <summary>
    /// This is called by the OnHotbarChanged event.
    /// It redraws all slots, icons, and highlights.
    /// </summary>
    void UpdateHotbarUI(List<ItemData> items, int selectedSlot)
    {
        // Loop through all slots
        for (int i = 0; i < hotbarSlots.Count; i++)
        {
            // Draw the item icon (or clear it if the slot is null)
            hotbarSlots[i].DrawSlot(items[i]);

            // Set the highlight
            if (i == selectedSlot)
            {
                hotbarSlots[i].SetHighlight(true);
            }
            else
            {
                hotbarSlots[i].SetHighlight(false);
            }
        }
    }
}