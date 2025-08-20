using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public string keyName = "DungeonKey";

    private void OnTriggerEnter(Collider other)
    {
        PlayerInventory inventory = other.GetComponent<PlayerInventory>();
        if (inventory != null)
        {
            inventory.AddKey(keyName);
            Debug.Log("Picked up key: " + keyName);
            Destroy(gameObject); // remove key from scene
        }
    }
}
