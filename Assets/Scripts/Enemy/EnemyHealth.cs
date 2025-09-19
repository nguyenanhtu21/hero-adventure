using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;
    private Enemy enemy;
    public Image healthBarFill;
    public GameObject healthBar;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
        enemy = GetComponent<Enemy>();
    }

    public void ChangeHealth(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        if (currentHealth <= 0)
        {
            Destroy(healthBar);
            enemy.Die();
        }
        else if (amount < 0)
        {
            enemy.Hurt();
        }

        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        healthBarFill.fillAmount = (float)currentHealth / maxHealth;
    }

}
