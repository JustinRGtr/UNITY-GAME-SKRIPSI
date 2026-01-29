using UnityEngine;

public class AudioController : MonoBehaviour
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

    // Method to enable audio for 15 seconds
    public void ActivateAudio()
    {
        if (audioSource != null)
        {
            StartCoroutine(PlayAudioForDuration(45f)); // 45 seconds
            
            StartCoroutine(DelayedPlay(0.1f)); // Play another instance slightly delayed for extra loudness
            StartCoroutine(DelayedPlay(0.2f)); // Play another instance slightly delayed for extra loudness
            StartCoroutine(DelayedPlay(0.2f)); // Play another instance slightly delayed for extra loudness
        }
    }
    private System.Collections.IEnumerator DelayedPlay(float delay)
{
    yield return new WaitForSeconds(delay);
    if (audioSource != null)
    {
        audioSource.Play();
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
