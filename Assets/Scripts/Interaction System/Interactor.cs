using UnityEngine.InputSystem;
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

public class Interactor : MonoBehaviour
{
    [Tooltip("The radius around the player to detect interactables.")]
    [SerializeField] float interactionRange = 3f;

    // The interactable we are currently targeting (the closest one)
    [HideInInspector] public Interactable interactableTarget;

    // The target from the previous frame, to check if it changed
    private Interactable previousTarget = null;

    private LayerMask interactableLayerMask;
    private InputAction interactAction;

    // Cache for performance
    private Collider[] collidersInRange = new Collider[20]; // Max 20 interactables at once
    private int numCollidersFound;

    void Start()
    {
        // This is the layer your interactable items are on
        interactableLayerMask = LayerMask.GetMask("Interactable", "Enemy", "NPC");

        interactAction = GetComponent<PlayerInput>().actions["Interact"];
        interactAction.performed += Interact;
    }

    void Update()
    {
        // Find the closest valid interactable
        interactableTarget = FindClosestInteractable();

        // Check if our target has changed since last frame
        if (interactableTarget != previousTarget)
        {
            // Turn off the UI for the old target
            if (previousTarget != null)
            {
                previousTarget.TargetOff();
            }

            // Turn on the UI for the new target
            if (interactableTarget != null)
            {
                interactableTarget.TargetOn();
            }

            // Update the previous target
            previousTarget = interactableTarget;
        }

        // --- This part is CRITICAL for World-Space UI ---
        // If we are still targeting the same item, we must call TargetOn() every frame
        // to update its UI position (for billboarding, etc.)
        // TargetOn() calls SetInteractableNamePosition() inside it.
        if (interactableTarget != null)
        {
            interactableTarget.TargetOn();
        }
    }

    private Interactable FindClosestInteractable()
    {
        // Find all colliders within the 'interactionRange' on the specified layer
        numCollidersFound = Physics.OverlapSphereNonAlloc(
            transform.position,
            interactionRange,
            collidersInRange,
            interactableLayerMask
        );

        Interactable closest = null;
        float minDistance = float.MaxValue;

        // Loop through all the colliders we found
        for (int i = 0; i < numCollidersFound; i++)
        {
            Collider col = collidersInRange[i];

            // Try to get an Interactable component from the collider
            if (col.TryGetComponent<Interactable>(out Interactable item))
            {
                // Make sure the item's script is still enabled
                if (!item.enabled) continue;

                // Find the distance to this item
                float distance = Vector3.Distance(transform.position, item.transform.position);

                // If it's the closest one so far, mark it
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closest = item;
                }
            }
        }

        return closest;
    }

    private void Interact(InputAction.CallbackContext obj)
    {
        // The rest of the interaction logic is the same!
        // We just interact with our 'interactableTarget' (the closest item)
        if (interactableTarget != null)
        {
            // Check distance (respects the item's custom interactionDistance)
            if (Vector3.Distance(transform.position, interactableTarget.transform.position) <= interactableTarget.interactionDistance)
            {
                // NOTE: This uses the inventory-compatible Interact(this) call
                interactableTarget.Interact(this);
            }
        }
        else
        {
            print("nothing to interact!");
        }
    }

    private void OnDestroy()
    {
        interactAction.performed -= Interact;
    }

    // This will draw a wire sphere in your Scene view so you can see the detection range
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}