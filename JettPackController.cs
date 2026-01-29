using UnityEngine;

public class JettPackController : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        // Ensure the AudioSource is disabled initially
        audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.enabled = false;
        }
    }

    // Method to enable audio for 16 seconds
    public void ActivateAudio()
    {
        if (audioSource != null)
        {
            StartCoroutine(PlayAudioForDuration(25f)); // 25 seconds
        }
    }

    private System.Collections.IEnumerator PlayAudioForDuration(float duration)
    {
        // Enable and play the audio
        audioSource.enabled = true;
        audioSource.Play();

        // Wait for the duration
        yield return new WaitForSeconds(duration);

        // Stop and disable the audio
        audioSource.Stop();
        audioSource.enabled = false;
    }
}
