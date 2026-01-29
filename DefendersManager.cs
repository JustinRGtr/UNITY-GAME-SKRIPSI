using UnityEngine;
using TMPro;

public class DefendersManager : MonoBehaviour
{
    public TextMeshProUGUI defendersLimitText; // Text for defenders limit
    public int maxDefenders = 5; // Maximum defenders allowed
    private int currentDefenders;

    public DefenderLimitPopUp popUpManager; // Reference to the pop-up manager script

    void Start()
    {
        currentDefenders = maxDefenders;
        UpdateDefendersText();
    }

    void Update()
    {
        // Simulate placing a defender with the "D" key
        if (Input.GetKeyDown(KeyCode.D))
        {
            TryPlaceDefender();
        }
    }

    public bool TryPlaceDefender()
    {
        if (currentDefenders > 0)
        {
            currentDefenders--;
            UpdateDefendersText();
            return true;
        }
        else
        {
            // Trigger the pop-up
            if (popUpManager != null)
            {
                popUpManager.ShowPopUp();
            }
            else
            {
                Debug.LogError("PopUpManager is not assigned in the Inspector!");
            }
            return false;
        }
    }

    private void UpdateDefendersText()
    {
        defendersLimitText.text = "Defenders Limit: " + currentDefenders;
    }
}
