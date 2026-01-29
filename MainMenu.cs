using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour

{
    public void PlayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void Level1 ()
    {
        SceneManager.LoadScene("Level1");
    }
    public void Level2 ()
    {
        SceneManager.LoadScene("Level2");
    }
    public void Level3 ()
    {
        SceneManager.LoadScene("Level3");
    }
    public void GoToMainMenu ()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void GoToLevelSelect ()
    {
        SceneManager.LoadScene("LevelSelect");
    }

    public void GoToSettings ()
    {
        SceneManager.LoadScene("Settings");
    }
    public void GoToCredits ()
    {
        SceneManager.LoadScene("Credits");
    }

    [SerializeField] Slider VolumeSlider;
    // Assign these in the Inspector
    [SerializeField] private Button level2Button;
    [SerializeField] private Button level3Button;

    void Start()
    {
        // Check PlayerPrefs for the highest unlocked level
        int highestUnlocked = PlayerPrefs.GetInt("highestLevelUnlocked", 1);

        // Disable Level 2 button if user hasn't unlocked it yet
        if (highestUnlocked < 2)
            level2Button.interactable = false;

        // Disable Level 3 button if user hasn't unlocked it yet
        if (highestUnlocked < 3)
            level3Button.interactable = false;
        if(!PlayerPrefs.HasKey("musicVolume"))     
        {
            PlayerPrefs.SetFloat("musicVolume", 1);
            Load();
        } 
        else
        {
            Load();
        }
    }

      public void ChangeVolume ()
    {
        AudioListener.volume = VolumeSlider.value;
        Save();
    }

    private void Load()
    {
        VolumeSlider.value = PlayerPrefs.GetFloat("musicVolume");
    }

    private void Save()
    {
        PlayerPrefs.SetFloat("musicVolume", VolumeSlider.value);
    }
    public void DeleteSaveData()
    {
    
        // Option B: Delete only the "highestLevelUnlocked" key
        PlayerPrefs.DeleteKey("highestLevelUnlocked");

        Debug.Log("Save data deleted. All progress reset to default.");
    }


}
