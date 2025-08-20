using UnityEngine;
using TMPro;

public class CardPopupUI : MonoBehaviour
{
    public GameObject popupPrefab; 
    public Transform canvasTransform; 
    public float displayTime = 5f;

    public void ShowPopup()
    {
        if (popupPrefab == null || canvasTransform == null)
        {
            Debug.LogWarning("Popup Prefab or Canvas Transform not assigned!");
            return;
        }

        
        GameObject popup = Instantiate(popupPrefab, canvasTransform);
        
       
        popup.SetActive(true);

        
        TMP_Text messageText = popup.transform.Find("CardMessage")?.GetComponent<TMP_Text>();
        if (messageText != null)
        {
            messageText.text = "You've found a new spell! Use it in battle to see what it does";
        }
        else
        {
            Debug.LogWarning("CardMessage TMP_Text not found in popup prefab!");
        }

    
        Destroy(popup, displayTime);
    }
}
