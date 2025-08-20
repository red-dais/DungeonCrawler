using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public List<string> keys = new List<string>();
    public List<string> cards = new List<string>();

    // Add a key
    public void AddKey(string keyName)
    {
        if (!keys.Contains(keyName))
        {
            keys.Add(keyName);
            Debug.Log("Key added: " + keyName);
        }
    }

    // Use a key (returns true if player had it)
    public bool UseKey(string keyName)
    {
        if (keys.Contains(keyName))
        {
            keys.Remove(keyName);
            Debug.Log("Key used: " + keyName);
            return true;
        }
        return false;
    }

    // Add a card
    public void AddCard(string cardName)
    {
        if (!cards.Contains(cardName))
        {
            cards.Add(cardName);
            Debug.Log("Card added: " + cardName);
        }
    }
}
