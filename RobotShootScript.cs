using UnityEngine;

public class RobotShootScript : MonoBehaviour
{
    public GameObject laserPrefab; // Drag the Lazer4 prefab here
    public Transform shootPoint;   // Create an empty GameObject at the shooting point and assign it here
    public float laserSpeed = 5f;  // Speed of the laser
    public float laserLifetime = 2f; // Lifetime of the laser to avoid clutter in the hierarchy
    private bool reachedCastle = false; // Tracks if the robot has reached the castle

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // This method will be called during the RobotShoot animation
    public void ShootLaser()
{
    if (reachedCastle) // Ensure the robot has reached the castle
    {
        // Spawn the laser
        if (laserPrefab != null && shootPoint != null)
        {
            GameObject laser = Instantiate(laserPrefab, shootPoint.position, Quaternion.identity);
            Rigidbody2D rb = laser.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.left * laserSpeed; // Adjust direction to shoot left
            }

            // Destroy the laser after its lifetime expires
            Destroy(laser, laserLifetime);
        }
    }
    else
    {
        Debug.LogWarning("ShootLaser called but robot hasn't reached the castle.");
    }
}

    // Call this method from WaypointFollower or another script when the robot reaches the castle
    public void OnReachedCastle()
    {
        if (!reachedCastle)
        {
            reachedCastle = true; // Mark as reached
            animator.SetTrigger("ReachedCastle"); // Trigger shooting animation
        }
    }
}
