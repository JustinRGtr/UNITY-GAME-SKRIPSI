using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 

public class ChapterManager : MonoBehaviour
{
    public Button chapter2Button;
    public Button chapter3Button;

    void Start()
    {
        LoadChapterProgress(); // Load the saved progress when the game starts
    }

    public void UnlockNextChapter(string completedLevel)
    {
        if (completedLevel == "Level1") 
        {
            PlayerPrefs.SetInt("Chapter2", 1); // Unlock Chapter 2
        }
        else if (completedLevel == "Level2") 
        {
            PlayerPrefs.SetInt("Chapter3", 1); // Unlock Chapter 3
        }

        PlayerPrefs.Save();
        LoadChapterProgress(); // Refresh UI
    }

    void LoadChapterProgress()
    {
        // Enable/Disable Chapter 2 Button
        chapter2Button.interactable = PlayerPrefs.GetInt("Chapter2", 0) == 1;

        // Enable/Disable Chapter 3 Button
        chapter3Button.interactable = PlayerPrefs.GetInt("Chapter3", 0) == 1;
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteAll(); // Clear all saved progress
        PlayerPrefs.Save();
        LoadChapterProgress(); // Refresh UI
    }

    public void LoadLevel(string levelName)
    {
        if (levelName == "Level1" || 
           (levelName == "Level2" && PlayerPrefs.GetInt("Chapter2", 0) == 1) || 
           (levelName == "Level3" && PlayerPrefs.GetInt("Chapter3", 0) == 1))
        {
            SceneManager.LoadScene(levelName);
        }
        else
        {
            Debug.Log("Level is locked! Complete the previous one first.");
        }
    }
}
