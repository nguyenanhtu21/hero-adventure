using UnityEngine;

public class EnemyArcher : Enemy
{
    [Header("Archer Settings")]
    public float moveSpeed = 2f;
    public float attackCooldown = 2f;
    private float attackTimer;
    public Transform shootPoint;
    public GameObject arrowPrefab;

    protected override void Start()
    {
        base.Start();
        attackTimer = 0f;
    }

    protected override void Patrol()
    {
        Idle();
    }

    protected override void Chase()
    {
        animator.SetBool("isMoving", true);

        Vector2 target = new Vector2(player.position.x, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        Flip();
    }

    protected override void Attack()
    {
        animator.SetBool("isMoving", false);

        if (attackTimer <= 0f)
        {
            animator.SetTrigger("Shoot");
            attackTimer = attackCooldown;
            Flip();
        }

        attackTimer -= Time.deltaTime;
    }

    public void ShootArrow()
    {
        if (arrowPrefab != null && shootPoint != null)
        {
            GameObject arrow = Instantiate(arrowPrefab, shootPoint.position, Quaternion.identity);
            Vector2 dir = (player.position - shootPoint.position).normalized;
            arrow.GetComponent<Arrow>().Initialize(dir, transform.localScale.x > 0);
        }
    }
}
