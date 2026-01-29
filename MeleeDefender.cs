using UnityEngine;

public class MeleeDefenderAttack : MonoBehaviour
{
    public float attackRange = 1.5f; // Adjust the range as needed
    public int attackDamage = 10; // Damage dealt per attack
    public float attackCooldown = 1.0f; // Cooldown between attacks
    private float attackTimer = 0f;
    
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            AttackNearestEnemy();
        }
    }

    void AttackNearestEnemy()
    {
        Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(transform.position, attackRange, LayerMask.GetMask("Enemy"));
        if (enemiesInRange.Length > 0)
        {
            Collider2D nearestEnemy = FindNearestEnemy(enemiesInRange);
            if (nearestEnemy != null)
            {
                // Trigger attack animation
                animator.SetTrigger("Attack");

                // Deal damage
                EnemyHealth enemyHealth = nearestEnemy.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(attackDamage);
                }

                // Reset attack cooldown
                attackTimer = attackCooldown;
            }
        }
    }

    Collider2D FindNearestEnemy(Collider2D[] enemies)
    {
        Collider2D closestEnemy = null;
        float minDistance = Mathf.Infinity;

        foreach (Collider2D enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestEnemy = enemy;
            }
        }

        return closestEnemy;
    }

    // Visualize the attack range in Unity Editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
