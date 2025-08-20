using UnityEngine;

public class CardPickup : MonoBehaviour
{
    public string cardName; // e.g., "Sun Ray"
    private CardPopupUI cardPopupUI;

    private void Start()
    {
        // Find the CardPopupUI in the scene
        cardPopupUI = FindObjectOfType<CardPopupUI>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Add the card to the player's inventory
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();
            if (inventory != null)
            {
                inventory.AddCard(cardName);
            }

            // Show the popup
            if (cardPopupUI != null)
            {
                cardPopupUI.ShowPopup();
            }
            else
            {
                Debug.LogWarning("CardPopupUI not found in scene!");
            }

            // Destroy the card object
            Destroy(gameObject);
        }
    }
}
