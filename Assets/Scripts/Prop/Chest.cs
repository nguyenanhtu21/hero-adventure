using System.Collections;
using UnityEngine;

public class Chest : MonoBehaviour
{
    [Header("Chest Items")]
    public ItemData goldItem;
    public ItemData hpPotionItem;
    public ItemData mpPotionItem;

    [Header("Reward Settings")]
    public Vector2Int goldRange = new Vector2Int(50, 200); // random vàng
    public Vector2Int hpRange = new Vector2Int(1, 3);      // random lọ máu
    public Vector2Int mpRange = new Vector2Int(1, 2);      // random lọ MP

    [Header("UI")]
    public GameObject uiNotificationPrefab;

    private bool isOpened = false;
    private bool canOpen = false;

    public PlayerStats playerStats;

    void Start()
    {
        playerStats = FindAnyObjectByType<PlayerStats>();
    }

    void Update()
    {
        if (isOpened) return;

        // PC input
        if (canOpen && Input.GetKeyDown(KeyCode.E))
        {
            OpenChest();
        }

        // Mobile input
        if (canOpen && MobileInput.Instance != null && MobileInput.Instance.openChestPressed)
        {
            OpenChest();
            MobileInput.Instance.openChestPressed = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canOpen = true;
            Debug.Log("Player có thể mở rương");
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canOpen = false;
            Debug.Log("Player rời khỏi rương");
        }
    }

    public void OpenChest()
    {
        isOpened = true;
        SoundManager.Instance.PlaySFX(SoundManager.Instance.openChestClip);
        int choice = Random.Range(0, 3);
        ItemData rewardItem = null;
        int amount = 0;

        switch (choice)
        {
            case 0: // tiền
                rewardItem = goldItem;
                amount = Random.Range(goldRange.x, goldRange.y + 1);
                playerStats.AddCoins(amount);
                break;

            case 1: // lọ máu
                rewardItem = hpPotionItem;
                amount = Random.Range(hpRange.x, hpRange.y + 1);
                playerStats.AddHpPotion(amount);
                break;

            case 2: // lọ MP
                rewardItem = mpPotionItem;
                amount = Random.Range(mpRange.x, mpRange.y + 1);
                playerStats.AddMpPotion(amount);
                break;
        }
        //Animation mở rương
        Animator anim = GetComponent<Animator>();
        if (anim != null) anim.SetTrigger("Open");

        StartCoroutine(ShowRewardUI(rewardItem, amount));
        Destroy(gameObject, 1.5f);
    }
    private IEnumerator ShowRewardUI(ItemData rewardItem, int amount)
    {
        // Delay 0.5s cho animation mở rương
        yield return new WaitForSeconds(0.5f);

        if (uiNotificationPrefab != null && rewardItem != null)
        {
            GameObject ui = Instantiate(uiNotificationPrefab);

            Transform parent = GameObject.Find("ChestNotificationUI")?.transform;
            if (parent != null)
                ui.transform.SetParent(parent, false);

            ChestNotification notif = ui.GetComponent<ChestNotification>();
            if (notif != null)
                notif.Setup(rewardItem.icon, amount);
        }
    }

}

