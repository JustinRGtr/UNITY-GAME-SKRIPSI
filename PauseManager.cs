using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenu; // Reference to the Pause Menu Canvas
    public GameObject pauseButton; // Reference to the Pause Button

    public void PauseGame()
    {
        // Enable the Pause Menu and disable the Pause Button
        pauseMenu.SetActive(true);
        pauseButton.SetActive(false);
        Time.timeScale = 0; // Freeze the game
    }

    public void ResumeGame()
    {
        // Disable the Pause Menu and enable the Pause Button
        pauseMenu.SetActive(false);
        pauseButton.SetActive(true);
        Time.timeScale = 1; // Resume the game
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1; // Ensure game is unpaused
        Debug.Log("Main Menu Loaded!"); // Placeholder for main menu action
    }
}
