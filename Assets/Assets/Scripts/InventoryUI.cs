using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public PlayerInventory playerInventory;
    public TextMeshProUGUI inventoryText;

    void Update()
    {
        if (playerInventory != null)
        {
            // Display key names
            string keysDisplay = playerInventory.keys.Count > 0 ? string.Join(", ", playerInventory.keys) : "None";

            // Display card names
            string cardsDisplay = playerInventory.cards.Count > 0 ? string.Join(", ", playerInventory.cards) : "None";

            inventoryText.text = $"Keys: {keysDisplay}\nCards: {cardsDisplay}";
        }
    }
}
