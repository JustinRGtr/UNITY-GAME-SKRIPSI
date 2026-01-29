using UnityEngine;
using UnityEngine.SceneManagement;

public class WinningScreenManager : MonoBehaviour
{
    public GameObject winningScreen; // Reference to the Winning Screen UI
    private EnemyHealth[] enemies; // Array to track all enemies

    void Start()
    {
        // Find all enemies in the scene
        enemies = FindObjectsOfType<EnemyHealth>();

        // Hide the winning screen at start
        winningScreen.SetActive(false);
    }

    void Update()
    {
        // Check if all enemies are gone
        if (AreAllEnemiesDefeated())
        {
            ShowWinningScreen();
        }
    }

    bool AreAllEnemiesDefeated()
    {
        foreach (var enemy in enemies)
        {
            if (enemy.gameObject.activeSelf) // If any enemy is still active, return false
                return false;
        }
        return true; // All enemies are defeated
    }

    void ShowWinningScreen()
    {
        winningScreen.SetActive(true);
    }

    // Button Functions
    public void OnContinueButton()
    {
        // Unlock Level 2 if not already unlocked
        int highestUnlocked = PlayerPrefs.GetInt("highestLevelUnlocked", 1);
        if (highestUnlocked < 2)
        {
            PlayerPrefs.SetInt("highestLevelUnlocked", 2);
        }
        SceneManager.LoadScene("Level2"); // Load Level 2 (Make sure Level 2 scene exists)
    }

    public void OnContinueButtonLevel3()
    {
        // Unlock Level 3 if not already unlocked
        int highestUnlocked = PlayerPrefs.GetInt("highestLevelUnlocked", 1);
        if (highestUnlocked < 3)
        {
            PlayerPrefs.SetInt("highestLevelUnlocked", 3);
        }
        SceneManager.LoadScene("Level3"); // Load Level 3 (Make sure Level 2 scene exists)
    }

    public void OnMainMenuButton()
    {
        SceneManager.LoadScene("MainMenu"); // Load Main Menu (Make sure MainMenu scene exists)
    }
    public void OnEpilogueButton()
    {
        SceneManager.LoadScene("Epilogue"); // Load Main Menu (Make sure MainMenu scene exists)
    }
    public void OnCreditsButton()
    {
        SceneManager.LoadScene("Credits"); // Load Main Menu (Make sure MainMenu scene exists)
    }
}
