using UnityEngine;
using UnityEngine.UI;

public class TutorialPopup : MonoBehaviour
{
    public Button startButton;

    void Start()
    {
        // Make sure panel is visible
        gameObject.SetActive(true);

        // Add a listener to the button
        startButton.onClick.AddListener(ClosePopup);
    }

    void ClosePopup()
    {
        gameObject.SetActive(false); // hide the popup
    }
}
