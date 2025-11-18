using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    [Header("Interaction Data")]
    public string interactableName = "";
    public float interactionDistance = 2;
    [SerializeField] bool isInteractable = true;

    InteractableNameText interactableNameText;
    GameObject interactableNameCanvas;

    public virtual void Start()
    {
        // Find the Canvas and Text component once
        interactableNameCanvas = GameObject.FindGameObjectWithTag("Canvas");
        if (interactableNameCanvas != null)
        {
            interactableNameText = interactableNameCanvas.GetComponentInChildren<InteractableNameText>();
        }
        else
        {
            Debug.LogError("Could not find GameObject with tag 'Canvas'!");
        }
    }

    // --- Added 'virtual' ---
    public virtual void TargetOn()
    {
        if (interactableNameText == null) return;
        interactableNameText.ShowText(this);
        interactableNameText.SetInteractableNamePosition(this);
    }

    // --- Added 'virtual' ---
    public virtual void TargetOff()
    {
        if (interactableNameText == null) return;
        interactableNameText.HideText();
    }

    /// <summary>
    /// Public-facing Interact method, called by the Interactor.
    /// We pass the 'interactor' (player) who is doing the interacting.
    /// </summary>
    public void Interact(Interactor interactor)
    {
        if (isInteractable)
        {
            Interaction(interactor);
        }
    }

    /// <summary>
    /// Protected virtual method for derived classes to override.
    /// </summary>
    protected virtual void Interaction(Interactor interactor)
    {
        // Base interaction logic (can be empty)
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }

    private void OnDestroy()
    {
        // Check if text component exists before trying to hide it
        if (interactableNameText != null)
        {
            TargetOff();
        }
    }
}