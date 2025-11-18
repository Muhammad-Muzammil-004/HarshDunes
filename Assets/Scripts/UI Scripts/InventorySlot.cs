using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // We need this for UI elements

/// <summary>
/// This script goes on EACH of your hotbar slot UI GameObjects.
/// It holds references to the UI elements for the icon and the highlight.
/// </summary>
public class InventorySlot : MonoBehaviour
{
    [Header("UI Elements")]
    [Tooltip("The UI Image component that will display the item's icon.")]
    public Image icon;

    [Tooltip("The UI GameObject (e.g., a glowing border) to show when this slot is selected.")]
    public GameObject highlight;

    /// <summary>
    /// Clears the slot, hiding the icon and highlight.
    /// </summary>
    public void ClearSlot()
    {
        icon.sprite = null;
        icon.enabled = false;
        highlight.SetActive(false);
    }

    /// <summary>
    /// Draws the item's icon in the slot.
    /// </summary>
    public void DrawSlot(ItemData item)
    {
        if (item == null)
        {
            ClearSlot();
            return;
        }

        icon.sprite = item.icon;
        icon.enabled = true;
    }

    /// <summary>
    /// Sets the highlight on or off.
    /// </summary>
    public void SetHighlight(bool isSelected)
    {
        highlight.SetActive(isSelected);
    }
}