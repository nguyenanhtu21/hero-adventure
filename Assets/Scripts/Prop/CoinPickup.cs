using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    public int coinValue = 10; // giá trị đồng xu

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerStats player = collision.GetComponent<PlayerStats>();
        if (player != null)
        {
            player.AddCoins(coinValue);
            SoundManager.Instance.PlaySFX(SoundManager.Instance.coinPickup);  
            Destroy(gameObject);   
        }
    }
}
