using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractableChest : Interactable
{
    [Header("Chest Animation")]
    public Animator animator;
    public bool isOpen;

    [Header("Chest State")]
    public bool isLocked;
    public bool hasBeenLooted;
    public string chestID; // For unlocking

    // --- Copied from InteractableLoot ---
    [Header("Loot Settings")]
    [Tooltip("The item prefabs to spawn when looted. These should be 'PickUpItem' prefabs.")]
    public List<GameObject> lootToSpawn;

    [Tooltip("How far from the object the loot should spawn.")]
    [SerializeField] float spawnRadius = 1.0f;
    // --- End Copied Section ---


    public override void Start()
    {
        base.Start();
        // If animator is not assigned, try to get it from this GameObject
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
        isOpen = false;
        hasBeenLooted = false; // Chests always start un-looted
    }

    protected override void Interaction(Interactor interactor)
    {
        base.Interaction(interactor);

        if (isLocked)
        {
            // --- Your Unlocking Logic ---
            // You can add your key-checking logic here.
            // For example, check if interactor.Inventory.HasItem("Key")
            print("This chest is locked.");

            /*
            Inventory inventory = interactor.GetComponent<Inventory>();
            if (inventory.HasItem(chestID)) // Assuming chestID is the "Key Name"
            {
                print("Unlocked with: " + chestID);
                inventory.RemoveItem(chestID);
                isLocked = false;
                OpenChest(); // Unlock and open
            }
            */
        }
        else
        {
            // --- Not locked, so just open or close ---
            if (!isOpen)
            {
                OpenChest();
            }
            else
            {
                CloseChest();
            }
        }
    }


    void CloseChest()
    {
        print("Closing the chest");
        if (animator != null)
        {
            animator.SetTrigger("CloseChest");
        }
        isOpen = !isOpen;
    }

    void OpenChest()
    {
        print("Opening the chest");
        if (animator != null)
        {
            animator.SetTrigger("OpenChest");
        }
        isOpen = !isOpen;

        // --- Spawn Loot (Only if it hasn't been looted yet) ---
        if (!hasBeenLooted)
        {
            if (lootToSpawn != null && lootToSpawn.Count > 0)
            {
                foreach (GameObject lootPrefab in lootToSpawn)
                {
                    if (lootPrefab != null)
                    {
                        // Calculate a random-ish spawn position near this object
                        Vector3 spawnOffset = new Vector3(
                            Random.Range(-0.5f, 0.5f),
                            0.5f, // Spawn slightly above ground
                            Random.Range(-0.5f, 0.5f)
                        );

                        if (spawnOffset.magnitude < 0.1f) spawnOffset = Vector3.forward;

                        Vector3 spawnPosition = transform.position + (spawnOffset.normalized * spawnRadius);

                        // Instantiate the loot prefab
                        Instantiate(lootPrefab, spawnPosition, Quaternion.identity);
                    }
                }
                print("Looted " + lootToSpawn.Count + " items from " + name);
            }
            else
            {
                print(name + " was opened, but it was empty.");
            }

            // --- Mark as Looted ---
            // This ensures we only spawn loot once.
            hasBeenLooted = true;
        }
    }
}