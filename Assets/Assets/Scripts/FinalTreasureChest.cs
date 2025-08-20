using UnityEngine;

public class FinalTreasureChest : MonoBehaviour
{
    public MainWinPopupUI winPopupUI;

    private bool opened = false;

    private void OnTriggerEnter(Collider other)
    {
        if (opened) return;

        if (other.CompareTag("Player"))
        {
            opened = true;

            if (winPopupUI != null)
            {
                winPopupUI.ShowWinPopup("Congratulations! You found the final treasure!");
            }

            
        }
    }
}
