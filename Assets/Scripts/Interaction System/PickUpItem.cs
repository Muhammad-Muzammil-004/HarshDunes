using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This component is placed on any item that can be picked up in the world.
/// It holds a reference to an ItemData (ScriptableObject) that defines what it is.
/// </summary>
public class PickUpItem : Interactable
{
    [Header("Item Data")]
    [Tooltip("The ScriptableObject that defines this item.")]
    public ItemData itemData;

    public override void Start()
    {
        base.Start();
        if (itemData != null)
        {
            interactableName = itemData.itemName;
        }
        else
        {
            Debug.LogError("PickUpItem '" + name + "' is missing its ItemData!");
        }
    }

    /// <summary>
    /// This is called when the player interacts with the item.
    /// It passes its ItemData to the player's inventory.
    /// </summary>
    protected override void Interaction(Interactor interactor)
    {
        base.Interaction(interactor);

        Inventory inventory = interactor.GetComponent<Inventory>();
        if (inventory != null)
        {
            // Give the item to the inventory and destroy this world object
            inventory.AddItem(itemData);
            Destroy(this.gameObject);
        }
        else
        {
            Debug.LogError("Interactor '" + interactor.name + "' does not have an Inventory component!");
        }
    }
}