using UnityEngine;

public class ResolutionManager : MonoBehaviour
{
    private static bool hasSetResolution = false;

    void Awake()
    {
        if (!hasSetResolution)
        {
            Screen.SetResolution(1280, 720, FullScreenMode.FullScreenWindow);
            hasSetResolution = true; // Ensure it only runs once
            DontDestroyOnLoad(gameObject); // Keep this object across scenes
        }
        else
        {
            Destroy(gameObject); // Prevent duplicate managers
        }
    }
}

