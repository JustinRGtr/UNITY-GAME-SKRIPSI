using UnityEngine;

public class DefenderLimitPopUp : MonoBehaviour
{
    public GameObject popUpPanel; // Reference to the pop-up panel

    // Show the pop-up message
    public void ShowPopUp()
    {
        popUpPanel.SetActive(true);
        // Optional: Automatically hide the pop-up after 2 seconds
        Invoke("HidePopUp", 2f);
    }

    // Hide the pop-up message
    public void HidePopUp()
    {
        popUpPanel.SetActive(false);
    }
}
