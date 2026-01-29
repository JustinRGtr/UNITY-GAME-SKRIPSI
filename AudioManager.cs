using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioSource musicSource;
    public AudioClip menuMusic;      // Music for MainMenu, Settings, etc.
    public AudioClip chapter1_2Music; // Music for Level1 and Level2
    public AudioClip chapter3Music;  // Music for Level3

    private string[] menuScenes = { "MainMenu", "Settings", "Tutorial", "LevelSelect", "Credits" }; // Epilogue removed
    private string[] chapter1_2Scenes = { "Level1", "Level2" };
    private string[] chapter3Scenes = { "Level3" };

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            PlayMusic(SceneManager.GetActiveScene().name);
        }
        else
        {
            Destroy(gameObject); // Prevent duplicate AudioManager instances
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusic(scene.name);
    }

    void PlayMusic(string sceneName)
    {
        if (sceneName == "Epilogue")
        {
            musicSource.Stop(); // Stop music when entering Epilogue
            return;
        }

        if (System.Array.Exists(menuScenes, scene => scene == sceneName))
        {
            if (musicSource.clip != menuMusic || !musicSource.isPlaying)
            {
                musicSource.clip = menuMusic;
                musicSource.Play();
            }
        }
        else if (System.Array.Exists(chapter1_2Scenes, scene => scene == sceneName))
        {
            if (musicSource.clip != chapter1_2Music || !musicSource.isPlaying)
            {
                musicSource.clip = chapter1_2Music;
                musicSource.Play();
            }
        }
        else if (System.Array.Exists(chapter3Scenes, scene => scene == sceneName))
        {
            if (musicSource.clip != chapter3Music || !musicSource.isPlaying)
            {
                musicSource.clip = chapter3Music;
                musicSource.Play();
            }
        }
        else
        {
            Debug.Log("Scene not recognized for music playback: " + sceneName);
        }
    }
}
