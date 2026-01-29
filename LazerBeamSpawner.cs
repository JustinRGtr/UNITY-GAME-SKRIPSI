using UnityEngine;

public class LazerBeamSpawner : MonoBehaviour
{
    public GameObject lazerPrefab; // Assign lazer4 prefab in the Inspector
    public Transform firePoint; // Assign an Empty GameObject at the spaceship's left side
    public float lazerSpeed = 10f; // Speed of the laser
    public float fireRate = 2f; // Time between each laser shot

    private float nextFireTime = 0f;

    public void FireLazer()
    {
        if (Time.time < nextFireTime) return; // Prevents firing too quickly
        nextFireTime = Time.time + fireRate; // Sets the next available fire time

        if (lazerPrefab == null || firePoint == null)
        {
            Debug.LogError("LazerPrefab or FirePoint is not assigned!");
            return;
        }

        // Instantiate the laser at the fire point position
        GameObject lazer = Instantiate(lazerPrefab, firePoint.position, Quaternion.identity);

        // Set the correct sorting order (layering)
        SpriteRenderer spriteRenderer = lazer.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = 2; // Adjust this value to make sure it's above other elements
        }

        // Add movement to the laser
        Rigidbody2D rb = lazer.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.left * lazerSpeed; // Shoots left
        }

        // Destroy the laser after 3 seconds to clean up
        Destroy(lazer, 1f);
    }
}
