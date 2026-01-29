using UnityEngine;

public class ExplosionController : MonoBehaviour
{
    public GameObject explosionObject; // The explosion GameObject to be controlled
    public float delayTime = 10f;      // Time (in seconds) after which the explosion will activate
    private bool timerStarted = false; // To track if the timer has started

    public void StartRound()
    {
        // Start the timer for the explosion when Start Round is triggered
        if (!timerStarted)
        {
            timerStarted = true;
            Invoke(nameof(ActivateExplosion), delayTime);
        }
    }

    private void ActivateExplosion()
    {
        if (explosionObject != null)
        {
            explosionObject.SetActive(true); // Enable the explosion object
            Debug.Log("Explosion activated!");
        }
        else
        {
            Debug.LogWarning("Explosion object is not assigned!");
        }
    }
}
