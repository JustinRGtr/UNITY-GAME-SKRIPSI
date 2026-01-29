using UnityEngine;

public class LightBanditRunningSound : MonoBehaviour
{
    private AudioSource AttackAudioSource;

    void Start()
    {
        AttackAudioSource = GetComponent<AudioSource>();

        // Ensure the sound does not play unless triggered
        if (AttackAudioSource != null)
        {
            AttackAudioSource.Stop();
        }
    }

    public void PlayRunningSound()
    {
        if (AttackAudioSource != null && !AttackAudioSource.isPlaying)
        {
            AttackAudioSource.Play();
        }
    }
}
