using UnityEngine;

public class EnemyMelee : Enemy
{
    [Header("Melee Settings")]
    public float speed = 2f;
    public Transform pointA;
    public Transform pointB;
    private Vector3 targetPoint;
    private EnemyAttack enemyAttack;

    protected override void Start()
    {
        base.Start();
        targetPoint = pointA.position;
        enemyAttack = GetComponent<EnemyAttack>();
    }

    protected override State DefaultState() => State.Patrol;

    protected override void Patrol()
    {
        animator.SetBool("isMoving", true);

        // hướng di chuyển hiện tại
        Vector2 dir = targetPoint - transform.position;
        transform.position = Vector2.MoveTowards(transform.position, targetPoint, speed * Time.deltaTime);

        // khi gần tới điểm thì đổi target
        if (Vector2.Distance(transform.position, targetPoint) < 0.2f)
        {
            targetPoint = targetPoint == pointA.position ? pointB.position : pointA.position;
        }

        // flip theo hướng targetPoint
        if ((dir.x > 0 && transform.localScale.x < 0) ||
            (dir.x < 0 && transform.localScale.x > 0))
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }

    protected override void Chase()
    {
        animator.SetBool("isMoving", true);
        Vector2 target = new Vector2(player.position.x, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
        Flip();
    }

    protected override void Attack()
    {
        animator.SetBool("isMoving", false);
        enemyAttack.TryAttack();
        Flip();
    }
}
