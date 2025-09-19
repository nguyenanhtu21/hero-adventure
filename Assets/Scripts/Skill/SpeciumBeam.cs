using UnityEngine;
using UnityEngine.UI;

public class SpeciumBeam : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject bigBeamPrefab;
    public GameObject smallBeamPrefab;

    [Header("MP Costs")]
    public int costBigBeam = 75;
    public int costSmallBeam = 35;

    public void Cast(PlayerStats playerStats, Transform firePoint, Animator animator)
    {
        float mpPercent = (float)playerStats.currentMP / playerStats.maxMP;

        if (mpPercent > 0.75f && playerStats.currentMP >= costBigBeam)
        {
            // Beam lớn
            playerStats.UseMana(costBigBeam);
            if (animator != null) animator.SetTrigger("SpeciumBig");

            Instantiate(bigBeamPrefab, firePoint.position, firePoint.rotation);
            Debug.Log("Specium Beam LỚN!");
        }
        else if (mpPercent <= 0.75f && playerStats.currentMP >= costSmallBeam)
        {
            // Beam nhỏ
            playerStats.UseMana(costSmallBeam);
            if (animator != null) animator.SetTrigger("SpeciumSmall");

            Instantiate(smallBeamPrefab, firePoint.position, firePoint.rotation);
            Debug.Log("Specium Beam nhỏ!");
        }
        else
        {
            Debug.Log("Không đủ MP để dùng Specium Beam!");
        }
    }
}
