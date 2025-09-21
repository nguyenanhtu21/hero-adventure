using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Animator animator;

    [Header("Ranges")]
    public float chaseRange = 5f;
    public float attackRange = 1f;

    protected enum State { Idle, Patrol, Chase, Attack, Hurt, Dead }
    protected State currentState = State.Idle;

    protected virtual void Start()
    {
        player = FindAnyObjectByType<PlayerStats>().transform;
        animator = GetComponent<Animator>();
    }

    protected virtual void Update()
    {
        if (currentState == State.Dead || currentState == State.Hurt) return;

        float distanceX = Mathf.Abs(player.position.x - transform.position.x);
        float distanceY = Mathf.Abs(player.position.y - transform.position.y);
        bool sameLevel = distanceY < 1f;

        // Chọn state
        if (sameLevel && distanceX <= attackRange)
            currentState = State.Attack;
        else if (sameLevel && distanceX <= chaseRange)
            currentState = State.Chase;
        else
            currentState = DefaultState();

        // gọi xử lý
        switch (currentState)
        {
            case State.Idle: Idle(); break;
            case State.Patrol: Patrol(); break;
            case State.Chase: Chase(); break;
            case State.Attack: Attack(); break;
        }
    }

    protected virtual State DefaultState() => State.Idle;

    protected virtual void Idle()
    {
        animator.SetBool("isMoving", false);
    }

    protected abstract void Patrol();
    protected abstract void Chase();
    protected abstract void Attack();

    public virtual void Hurt()
    {
        if (currentState == State.Dead) return;
        currentState = State.Hurt;
        animator.SetTrigger("Hurt");
    }

    public virtual void Die()
    {
        currentState = State.Dead;
        animator.SetTrigger("Die");
        if (gameObject.CompareTag("Boss"))
        {
            GameManager.Instance.Win();
        }

        Destroy(gameObject, 2f);
    }

    protected void Flip()
    {
        if ((player.position.x > transform.position.x && transform.localScale.x < 0) ||
            (player.position.x < transform.position.x && transform.localScale.x > 0))
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }

    public void EndHurt()
    {
        currentState = DefaultState();
    }
}
