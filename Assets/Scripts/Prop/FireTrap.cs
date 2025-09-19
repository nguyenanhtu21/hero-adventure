using UnityEngine;

public class FireTrap : MonoBehaviour
{
    [Header("Trap Settings")]
    public int damage = 20;
    public float fireDuration = 1f;   
    public float cooldown = 3f;    
    public bool repeatable = true;  

    [Header("Components")]
    public Animator animator;
    public AudioSource audioSource;
    public Transform damagePoint;  
    public float damageRadius = 1f;  
    public LayerMask playerLayer;   

    private bool isActive = false;
    private float cooldownTimer = 0f;

    void Update()
    {
        if (isActive)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0)
            {
                isActive = false;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isActive) return;

        if (collision.CompareTag("Player"))
        {
            // animation
            if (animator != null)
                animator.SetTrigger("Trigger");

            //Play sound
            if (audioSource != null)
                audioSource.Play();

            //Set trap active
            isActive = true;
            cooldownTimer = cooldown;

            if (!repeatable)
            {
                Destroy(gameObject, fireDuration);
            }
        }
    }

    public void DealDamage()
    {
        Collider2D hit = Physics2D.OverlapCircle(damagePoint.position, damageRadius, playerLayer);
        if (hit != null)
        {
            PlayerStats stats = hit.GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.TakeDamage(damage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (damagePoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(damagePoint.position, damageRadius);
        }
    }
}
