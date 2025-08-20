using UnityEngine;
using TMPro;

public class WinPopupUI : MonoBehaviour
{
    public GameObject popupPrefab; 
    public Transform canvasTransform;

    public void ShowWinPopup(string message)
    {
        if (popupPrefab == null || canvasTransform == null)
        {
            Debug.LogError("WinPopupUI: Missing prefab or canvasTransform!");
            return;
        }

        // Spawn the popup
        GameObject popup = Instantiate(popupPrefab, canvasTransform);
        popup.SetActive(true);

        // Find the text inside
        TMP_Text messageText = popup.transform.Find("WinMessage")?.GetComponent<TMP_Text>();
        if (messageText != null)
        {
            messageText.text = message;
        }
        else
        {
            Debug.LogError("WinPopupUI: WinMessage not found in prefab!");
        }

        // Auto destroy after 5 seconds
        Destroy(popup, 5f);
    }
}
