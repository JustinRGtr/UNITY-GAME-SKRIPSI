using UnityEngine;
using UnityEngine.UI;

public class CastleHealth : MonoBehaviour
{
    public Slider healthBar; // Assign your slider in the Inspector
    public float maxHealth = 200f;
    private float currentHealth;

    public GameOverManager gameOverManager; // Reference to the GameOverManager

    void Start()
    {
        currentHealth = maxHealth; // Set the health to max at the start
        healthBar.maxValue = maxHealth;
        healthBar.value = maxHealth;
        healthBar.interactable = false; // Ensure the slider is not interactable
    }

    // Call this method when an enemy attacks
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        healthBar.value = currentHealth;

        // If health reaches 0, trigger game over
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            gameOverManager.ShowGameOverScreen(); // Trigger the game over screen
        }
    }

    // Optional: Remove the manual damage simulation if enemies now handle it
    // void Update()
    // {
    //     if (Input.GetKeyDown(KeyCode.Space)) // Press Space to simulate damage
    //     {
    //         TakeDamage(10f); // Decrease health by 10
    //     }
    // }
}
