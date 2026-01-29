using UnityEngine;

public class RobotSoundController : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        // Ensure the AudioSource is not playing initially
        if (audioSource != null)
        {
            audioSource.Stop(); // Stop any sound that might be playing
        }
    }

    public void PlayGunSound()
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
}
