using UnityEngine;

public class LightBanditMovementSound : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        // Ensure the AudioSource is not playing initially
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }

    public void PlayMovementSound()
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    public void StopMovementSound()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}
