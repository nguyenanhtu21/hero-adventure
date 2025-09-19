using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public int damage = 15;
    public float attackRange = 0.5f;
    public float attackCooldown = 1f;
    public Transform attackPoint;
    public LayerMask playerLayer;
    private float attackTimer;

    [Header("Components")]
    public Animator animator;

    void Update()
    {
        if (attackTimer > 0)
            attackTimer -= Time.deltaTime;
    }

    public void TryAttack()
    {
        if (attackTimer > 0) return;
        
        if (CompareTag("Boss"))
        {
            int randomSkill = Random.Range(1, 4); // 1 → 3
            switch (randomSkill)
            {
                case 1: animator.SetTrigger("Attack1"); break;
                case 2: animator.SetTrigger("Attack2"); break;
                case 3: animator.SetTrigger("Attack3"); break;
            }
        }
        else
        {
            // Enemy thường
            animator.SetTrigger("Attack");
        }

        attackTimer = attackCooldown;
    }

    public void DealDamage()
    {
        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, attackRange, playerLayer);
        if (hit != null)
        {
            hit.GetComponent<PlayerStats>().TakeDamage(damage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
