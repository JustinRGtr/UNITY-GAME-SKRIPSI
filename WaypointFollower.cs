using UnityEngine;

public class WaypointFollower : MonoBehaviour
{
    public Transform[] waypoints; // Array of waypoints
    public float speed = 2f; // Movement speed
    private int currentWaypointIndex = 0; // Index to track the current waypoint
    private bool reachedLastWaypoint = false; // Check if last waypoint is reached
    public bool canMove = false; // Controls when the enemy can start moving

    private Animator animator; // Reference to Animator component
    public CastleHealth castleHealth; // Reference to the CastleHealth script
    public float damage = 10f; // Damage dealt to the castle per attack
    public float attackInterval = 0.8f; // Time between attacks
    private float attackCooldown = 0f; // Tracks time between attacks
    private RobotShootScript robotShootScript; // Reference to RobotShootScript



    void Start()
    {
        animator = GetComponent<Animator>(); // Get Animator component
        robotShootScript = GetComponent<RobotShootScript>(); // Get RobotShootScript component

    }

    void Update()
    {
        // If movement is not allowed or the last waypoint is reached, return
        if (!canMove)
            return;

        if (!reachedLastWaypoint)
        {
            MoveToWaypoint();
        }
        else
        {
            AttackCastle(); // Start attacking
        }
    }

    void MoveToWaypoint()
    {
        // Move towards the current waypoint
        Transform targetWaypoint = waypoints[currentWaypointIndex];
        transform.position = Vector2.MoveTowards(transform.position, targetWaypoint.position, speed * Time.deltaTime);

        // Check if the object has reached the current waypoint
        if (Vector2.Distance(transform.position, targetWaypoint.position) < 0.1f)
        {
            // If the current waypoint is the last one, stop
            if (currentWaypointIndex >= waypoints.Length - 1)
            {
                reachedLastWaypoint = true;
                animator.SetTrigger("ReachedCastle"); // Trigger attack animation
                if (robotShootScript != null)
                {
                    robotShootScript.OnReachedCastle(); // Notify RobotShootScript
                }
                return;
            }

            // Otherwise, move to the next waypoint
            currentWaypointIndex++;
            FlipSpriteDirection(currentWaypointIndex);
        }
    }

    void AttackCastle()
    {
        if (attackCooldown <= 0f)
        {
            Debug.Log("Bandit is attacking the castle!");
            castleHealth.TakeDamage(damage); // Apply damage to the castle
            attackCooldown = attackInterval; // Reset cooldown
        }
        else
        {
            attackCooldown -= Time.deltaTime; // Count down the cooldown
        }
    }

    // Flip the sprite to face the movement direction
    void FlipSpriteDirection(int waypointIndex)
    {
        if (CompareTag("Spaceship")) // Spaceship follows predefined rotations
        {
            float angle = 0;

            // 🔥 Set the spaceship's rotation manually per waypoint
            switch (waypointIndex)
            {
                case 1: angle = -90; break; // Moving RIGHT
                case 2: angle = 180; break; // Moving DOWN
                case 3: angle = -90; break; // Moving RIGHT
                case 4: angle = 0; break; // Moving UP
                case 5: angle = -90; break; // Moving RIGHT
                case 6: angle = 180; break; // Moving DOWN
                case 7: angle = 90; break; // Moving LEFT
            }

            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        else // Other enemies just flip left or right
        {
            Transform targetWaypoint = waypoints[waypointIndex];
            if (transform.position.x < targetWaypoint.position.x)
            {
                transform.localScale = new Vector3(-1, 1, 1); // Face right
            }
            else if (transform.position.x > targetWaypoint.position.x)
            {
                transform.localScale = new Vector3(1, 1, 1); // Face left
            }
        }
    }
}