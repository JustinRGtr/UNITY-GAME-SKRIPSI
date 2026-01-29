using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadMainMenu()
    {
        Time.timeScale = 1f; // Ensure game resumes before switching scenes
        SceneManager.LoadScene("MainMenu"); // Replace "MainMenu" with your scene's name
    }

    public void QuitGame()
    {
        Application.Quit(); // For standalone builds
        Debug.Log("Game Quit!"); // This will show in the editor
    }
}
