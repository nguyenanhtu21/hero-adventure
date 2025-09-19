using UnityEngine;

public class Arrow : MonoBehaviour
{
    public float speed = 6f;
    public int damage = 10;
    public float lifetime = 5f;
    private Vector2 direction;

    public void Initialize(Vector2 dir, bool facingRight)
    {
        direction = dir.normalized;

        if (!facingRight)
            transform.localScale = new Vector3(-1, 1, 1);

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerStats ps = collision.GetComponent<PlayerStats>();
            if (ps != null)
            {
                ps.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
