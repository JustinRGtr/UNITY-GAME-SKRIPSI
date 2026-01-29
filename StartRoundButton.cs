using UnityEngine;
using System.Collections.Generic; // Required for List<T>
using UnityEngine.SceneManagement; // Required for Scene Managemen
public class StartRoundButton : MonoBehaviour
{

    public static bool gameStarted = false;
    public WaypointFollower[] enemies; // Assign all enemies in the Inspector
    public ExplosionController explosionController; // Reference to the ExplosionController script
    public LightBanditRunningSound[] runningSounds; // Assign LightBanditRunningSound components in the Inspector
    public AudioController runningSoundController; // Reference to the AudioController script
    public JettPackController JettpackSound;  // Reference to the JettPackController script

    public string defenderTag = "Defender"; // Make sure all defenders have this tag
    public GameObject defenderGrid; // Assign this in the Inspector (or find it dynamically)
     private void Awake()
    {
        //Reset gameStarted every time the level is loaded
        gameStarted = false;
    }
    public void OnStartRound()
    {

        if (gameStarted) return; // Prevent multiple button presses

        gameStarted = true; // Lock defender placement

 // Hide DefenderGrid so it no longer appears on screen
        if (defenderGrid != null)
        {
            defenderGrid.SetActive(false);
        }
        else
        {
            Debug.LogWarning("DefenderGrid is not assigned in the Inspector!");
        }
        // Find all dynamically spawned defenders based on their tag
        GameObject[] defenders = GameObject.FindGameObjectsWithTag(defenderTag);
        List<Animator> characterAnimators = new List<Animator>();

        foreach (GameObject defender in defenders)
        {
            Animator animator = defender.GetComponent<Animator>();
            if (animator != null)
            {
                characterAnimators.Add(animator);
            }
        }

        // Start the animation transition for all dynamically found defenders
        foreach (var animator in characterAnimators)
        {
            if (animator != null)
            {
                animator.SetTrigger("STARTBUTTON");
            }
            else
            {
                Debug.LogWarning("One of the Character Animators is not assigned!");
            }
        }

        // Enable movement for all enemies
        foreach (var enemy in enemies)
        {
            enemy.canMove = true;
        }

        // Start the explosion timer
        if (explosionController != null)
        {
            explosionController.StartRound();
        }
        else
        {
            Debug.LogWarning("ExplosionController is not assigned!");
        }

        // Play running sound effects
        foreach (var sound in runningSounds)
        {
            if (sound != null)
            {
                sound.PlayRunningSound();
            }
        }

        // Activate the running sound for 15 seconds
        if (runningSoundController != null)
        {
            runningSoundController.ActivateAudio();
        }
        else
        {
            Debug.LogWarning("RunningSoundController is not assigned!");
        }

        // Activate the jetpack sound
        if (JettpackSound != null)
        {
            JettpackSound.ActivateAudio();
        }
        else
        {
            Debug.LogWarning("JettpackSound is not assigned!");
        }
    }
}
