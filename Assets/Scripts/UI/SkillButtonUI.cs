using UnityEngine;
using UnityEngine.UI;

public class SkillButtonUI : MonoBehaviour
{
    [Header("Skill Sprites")]
    public Sprite normalSkillSprite;
    public Sprite strongSkillSprite;

    [Header("References")]
    public PlayerStats playerStats;
    public Image skillIcon;
    void Start()
    {
        if (playerStats == null)
            playerStats = FindAnyObjectByType<PlayerStats>();

        if (skillIcon == null)
            skillIcon = transform.Find("SkillIcon").GetComponent<Image>();
    }

    void Update()
    {
        if (playerStats == null || skillIcon == null) return;

        // Nếu MP >= 75% → skill mạnh
        if (playerStats.GetMpPercent() >= 0.75f)
        {
            skillIcon.sprite = strongSkillSprite;
        }
        else // dưới 75% → skill thường
        {
            skillIcon.sprite = normalSkillSprite;
        }
    }
}
