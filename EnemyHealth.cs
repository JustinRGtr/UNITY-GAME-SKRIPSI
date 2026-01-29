using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 100f; // Maximum HP
    private float currentHealth;
    public Slider healthSlider; // Assign in Inspector

    void Start()
    {
        currentHealth = maxHealth; // Set full HP at start
        UpdateHealthUI(); // Update HP bar

    }

 void Update()
{
    if (Input.GetKeyDown(KeyCode.Space))
    {
        TakeDamage(0f); // Press SPACE to deal 0 damage
    }
}

    // Function to take damage
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        UpdateHealthUI();
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Update the HP bar UI
    private void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth / maxHealth;
        }
    }

    // Enemy dies when HP reaches 0
    private void Die()
    {
        gameObject.SetActive(false); // Hides enemy (simulate death)
        // Add additional effects like explosion if needed
    }
}
