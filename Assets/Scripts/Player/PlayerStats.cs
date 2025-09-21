using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    [Header("Stats")]
    public int maxHP = 100;
    public int maxMP = 50;
    public int currentHP;
    public int currentMP;
    public int coins = 0;
    public int coinsQty = 0;
    public int HPpotionQty = 0;
    public int MPpotionQty = 0;

    [Header("UI")]
    public Image hpFill;
    public Image mpFill;
    public TextMeshProUGUI hpPotionQtyText;
    public TextMeshProUGUI mpPotionQtyText;
    public TextMeshProUGUI coinQtyText;

    [Header("Components")]
    public Animator animator;
    public Rigidbody2D rb;
    public bool isDead = false;

    void Start()
    {
        currentHP = maxHP;
        currentMP = maxMP;
        UpdateUI();
    }

    public float GetMpPercent()
    {
        return (float)currentMP / maxMP;
    }

    public void TakeDamage(int amount)
    {
        currentHP -= amount;

        if (currentHP <= 0)
        {
            currentHP = 0;
            Die();
        }
        else
        {
            animator.SetTrigger("Hurt");
        }

        UpdateUI();
    }


    public void Heal(int amount)
    {
        currentHP += amount;
        if (currentHP > maxHP) currentHP = maxHP;
        SoundManager.Instance.PlaySFX(SoundManager.Instance.changeMPHPClip);
        UpdateUI();
    }

    public void UseMana(int amount)
    {
        currentMP -= amount;
        if (currentMP < 0) currentMP = 0;
        UpdateUI();
    }

    public void RestoreMana(int amount)
    {
        currentMP += amount;
        if (currentMP > maxMP) currentMP = maxMP;
        SoundManager.Instance.PlaySFX(SoundManager.Instance.changeMPHPClip);
        UpdateUI();
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        animator.SetTrigger("Die");
        SoundManager.Instance.PlaySFX(SoundManager.Instance.gameOverClip);

        GetComponent<PlayerMovement>().enabled = false;
        GetComponent<PlayerAttack>().enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        GetComponent<Rigidbody2D>().simulated = false;
    }

    public void OnDeathAnimationEnd()
    {
        GameManager.Instance.GameOver();
    }

    public bool IsDead()
    {
        return isDead;
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        UpdateUI();
    }

    public void AddHpPotion(int amount)
    {
        HPpotionQty += amount;
        UpdateUI();
    }

    public void AddMpPotion(int amount)
    {
        MPpotionQty += amount;
        UpdateUI();
    }

    public void UseHpPotion(int healAmount)
    {
        if (HPpotionQty > 0 && currentHP < maxHP)
        {
            HPpotionQty--;
            Heal(healAmount);
            UpdateUI();
        }
    }

    public void UseMpPotion(int restoreAmount)
    {
        if (MPpotionQty > 0 && currentMP < maxMP)
        {
            MPpotionQty--;
            RestoreMana(restoreAmount);
        }
    }


    void UpdateUI()
    {
        hpFill.fillAmount = (float)currentHP / maxHP;
        mpFill.fillAmount = (float)currentMP / maxMP;

        coinQtyText.text = $"{coins}";
        hpPotionQtyText.text = $"{HPpotionQty}";
        mpPotionQtyText.text = $"{MPpotionQty}";
    }
}
