using UnityEngine;

public class InteractableItem : MonoBehaviour
{
    [SerializeField] private string itemName;

    public string getItemName()
    {
        return itemName;
    }
}