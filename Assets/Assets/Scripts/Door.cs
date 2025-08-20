using UnityEngine;

public class Door : MonoBehaviour
{
    public string requiredKey = "DungeonKey";
    public float interactionRange = 3f; // How close player must be

    private void OnMouseDown()
    {
        // Find the player
        PlayerInventory inventory = FindObjectOfType<PlayerInventory>();
        if (inventory != null)
        {
            // Find the player GameObject
            GameObject player = inventory.gameObject;

            // Check distance
            float distance = Vector3.Distance(player.transform.position, transform.position);
            if (distance > interactionRange)
            {
                Debug.Log("You are too far from the door!");
                return;
            }

            // Attempt to use the key
            if (inventory.UseKey(requiredKey))
            {
                Debug.Log("Door opened!");
                Destroy(gameObject); // Remove the door
            }
            else
            {
                Debug.Log("You need the key to open this door!");
            }
        }
    }
}
