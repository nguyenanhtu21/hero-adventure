using Unity.VisualScripting;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public int damage = 30;
    public Transform attackPoint;
    public LayerMask enemyLayer;
    public Animator animator;
    public float attackCooldown = 2f;
    public float timer;
    public float attackRange = 1f;
    public PlayerStats playerStats;
    public Transform skillCastPoint;

    [Header("Specium Beam Prefabs")]
    public GameObject bigBeamPrefab;
    public GameObject smallBeamPrefab;

    [Header("Mana Cost")]
    public int costBigBeam = 75;
    public int costSmallBeam = 45;


    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            CastBeam();
        }
    }

    public void Attack()
    {
        if (timer <= 0)
        {
            animator.SetTrigger("Attack");
            SoundManager.Instance.PlaySFX(SoundManager.Instance.attackClip);
            timer = attackCooldown;
        }
    }

    public void CastBeam()
    {
        if (playerStats.IsDead()) return;

        float mpPercent = (float)playerStats.currentMP / playerStats.maxMP;

        // beam lớn
        if (mpPercent > 0.75f && playerStats.currentMP >= costBigBeam)
        {
            playerStats.UseMana(costBigBeam);

            SpawnBeam(bigBeamPrefab);
            SoundManager.Instance.PlaySFX(SoundManager.Instance.castSkillClip);
        }
        // beam nhỏ
        else if (mpPercent <= 0.75f && playerStats.currentMP >= costSmallBeam)
        {
            playerStats.UseMana(costSmallBeam);
            SpawnBeam(smallBeamPrefab);
            SoundManager.Instance.PlaySFX(SoundManager.Instance.castSkillClip);
        }
    }

    void SpawnBeam(GameObject prefab)
    {
        if (prefab == null) return;

        GameObject beam = Instantiate(prefab, skillCastPoint.position, Quaternion.identity);

        // beam quay theo hướng nhìn của player
        if (transform.localScale.x < 0)
        {
            beam.transform.rotation = Quaternion.Euler(0, 180f, 0);
        }
    }

    public void DealDamage()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);
        if (enemies.Length > 0)
        {
            enemies[0].GetComponent<EnemyHealth>().ChangeHealth(-damage);
            SoundManager.Instance.PlaySFX(SoundManager.Instance.attackHitClip);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}