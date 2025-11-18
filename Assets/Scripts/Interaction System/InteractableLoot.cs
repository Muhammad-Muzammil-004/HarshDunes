using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractableLoot : Interactable
{
    [Header("Loot Settings")]
    [Tooltip("The item prefabs to spawn when looted. These should be 'PickUpItem' prefabs.")]
    public List<GameObject> lootToSpawn;

    [Tooltip("How far from the object the loot should spawn.")]
    [SerializeField] float spawnRadius = 1.0f;

    [Tooltip("Set to true if this object has already been looted.")]
    public bool hasBeenLooted = false;

    public override void Start()
    {
        base.Start();

        // Optional: If it's already looted when the game starts, update its name
        if (hasBeenLooted)
        {
            interactableName = interactableName + " (Looted)";
        }
    }

    /// <summary>
    /// This is called when the player interacts with the object.
    /// </summary>
    protected override void Interaction(Interactor interactor)
    {
        base.Interaction(interactor);

        // 1. Check if we've already looted this
        if (hasBeenLooted)
        {
            print("This has already been looted.");
            return; // Do nothing
        }

        // 2. --- Spawn Loot ---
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

                    // Ensure the offset is not zero, or give it a default
                    if (spawnOffset.magnitude < 0.1f)
                    {
                        spawnOffset = Vector3.right;
                    }

                    // Use .normalized * radius to get a consistent distance
                    Vector3 spawnPosition = transform.position + (spawnOffset.normalized * spawnRadius);

                    // Instantiate the loot prefab (which should be a PickUpItem)
                    Instantiate(lootPrefab, spawnPosition, Quaternion.identity);
                }
            }
            print("Looted " + lootToSpawn.Count + " items from " + name);
        }
        else
        {
            print(name + " was looted, but it was empty.");
        }

        // 3. --- Mark as Looted ---
        hasBeenLooted = true;

        // Update the name (this will show on the next TargetOn, but we'll hide it)
        interactableName = interactableName + " (Looted)";

        // We disable this script component, so it can't be interacted with again.
        // This is better than DisableCollider() because it keeps the collider
        // for physics, but removes the "Interactable" behavior.
        this.enabled = false;

        // 4. Turn off the UI text immediately
        TargetOff();
    }

    // We no longer need the DisableCollider() method
}