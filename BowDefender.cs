using UnityEngine;
using System.Collections;

public class BowDefender : MonoBehaviour
{
    public GameObject arrowPrefab; // Assign the arrow prefab in the Inspector
    public Transform firePoint; // Position where the arrow will be spawned
    public float attackRange = 5f; // Range to find the nearest enemy
    public float attackRate = 1f; // How often it attacks
    private float attackCooldown = 0f;

    void Update()
    {
        attackCooldown -= Time.deltaTime;

        if (attackCooldown <= 0f)
        {
            GameObject targetEnemy = FindNearestEnemy();
            if (targetEnemy != null)
            {
                Attack(targetEnemy);
                attackCooldown = attackRate;
            }
        }
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy"); // Find all enemies
        GameObject nearestEnemy = null;
        float shortestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < shortestDistance && distance <= attackRange)
            {
                shortestDistance = distance;
                nearestEnemy = enemy;
            }
        }
        return nearestEnemy;
    }

    void Attack(GameObject enemy)
    {
        GameObject targetEnemy = FindNearestEnemy();

    // Check if the target is null or has been destroyed
    if (targetEnemy == null || !targetEnemy.activeInHierarchy)
    {
        return; // Stop attack if no valid target
    }

    // Instantiate arrow at the firePoint position
    GameObject arrow = Instantiate(arrowPrefab, firePoint.position, Quaternion.identity);
    ArrowProjectile arrowScript = arrow.GetComponent<ArrowProjectile>();

    if (arrowScript != null)
    {
        arrowScript.SetTarget(targetEnemy.transform);
    }
    }
}
