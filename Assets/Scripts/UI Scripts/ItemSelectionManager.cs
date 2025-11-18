using UnityEngine;
using TMPro;
using NUnit.Framework.Constraints;

public class ItemSelectionManager : MonoBehaviour
{
    public float collectRange = 2f;
    private InteractableItem nearbyItem;
    public TMP_Text itemLabel;

    public TMP_Text plantCountText;
    private int plantCount = 0;
   
    
    void OnTriggerEnter(Collider other)
    {
        InteractableItem item = other.GetComponent<InteractableItem>();
        if(item != null)
        {
            nearbyItem = item;
            ShowPrompt(item.getItemName());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.GetComponent<InteractableItem>() == nearbyItem)
        {
            nearbyItem = null;
            HidePrompt();
        }
    }
    void Update()
    {
        if(nearbyItem != null && Input.GetKeyDown(KeyCode.E))
        {
            CollectItem(nearbyItem);
            HidePrompt();
        }
    }

    void CollectItem(InteractableItem item)
    {
        Debug.Log($"Picked Up {0}", nearbyItem);
        item.gameObject.SetActive(false);
        plantCount++;
        plantCountText.text = "Plants: " + plantCount;
    }

    void ShowPrompt(string itemName)
    {
        itemLabel.text = $"Press [E] to collect {itemName}";
        itemLabel.gameObject.SetActive(true);
    }

    void HidePrompt()
    {
        if (itemLabel != null)
        {
            itemLabel.gameObject.SetActive(false);
        }
    }
}
