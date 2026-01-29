using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Import SceneManager

public class DefenderInventoryUI : MonoBehaviour
{
    public DefenderPlacement defenderPlacement; // Reference to DefenderPlacement script
    public Text defenderLimitText; // UI text showing remaining defenders
    public int defenderLimit = 4; // Maximum defenders player can place
    public Button ifDefenderButton; // Assign in Inspector
    public Button conditionalDefenderButton; // Assign in Inspector
    public Button loopDefenderButton; // Assign in Inspector

void Start()
    {
        CheckChapterRestrictions(); // Run check at start
    }

    void CheckChapterRestrictions()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "Level1")
        {
            // Only Conditional Defender is available in Chapter 1
            ifDefenderButton.interactable = false;
            conditionalDefenderButton.interactable = true;
            loopDefenderButton.interactable = false;
        }
        else if (currentScene == "Level2")
        {
            // Conditional & Loop Defender available in Chapter 2
            ifDefenderButton.interactable = false;
            conditionalDefenderButton.interactable = true;
            loopDefenderButton.interactable = true;
        }
        else if (currentScene == "Level3")
        {
            // All Defenders are available in Chapter 3
            ifDefenderButton.interactable = true;
            conditionalDefenderButton.interactable = true;
            loopDefenderButton.interactable = true;
        }
    }
   
    public void SelectIfDefender()
    {
        if (defenderLimit > 0)
        {
            defenderPlacement.SelectDefender(0); // Select If defender
            ReduceDefenderLimit();
        }
    }

    public void SelectConditionalDefender()
    {
        if (defenderLimit > 0)
        {
            defenderPlacement.SelectDefender(1); // Select Conditional defender
            ReduceDefenderLimit();
        }
    }

    public void SelectLoopDefender()
    {
        if (defenderLimit > 0)
        {
            defenderPlacement.SelectDefender(2); // Select Loop defender
            ReduceDefenderLimit();
        }
    }

    public void ReduceDefenderLimit()
    {
        defenderLimit--; // Reduce count
        defenderLimitText.text = "Defenders Left: " + defenderLimit;

        if (defenderLimit <= 0)
        {
            Debug.Log("No more defenders can be placed!");
        }
    }
}