using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MainWinPopupUI : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI messageText;
    public Button closeButton;

    void Start()
    {
        if (closeButton != null)
            closeButton.onClick.AddListener(HidePopup);

        panel.SetActive(false);
    }

    public void ShowWinPopup(string message)
    {
        if (panel != null && messageText != null)
        {
            messageText.text = message;
            panel.SetActive(true);
        }
    }

    public void HidePopup()
    {
        if (panel != null)
            panel.SetActive(false);
    }
}
