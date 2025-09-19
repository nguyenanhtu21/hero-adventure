using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopUIManager : MonoBehaviour
{
    [System.Serializable]
    public class ShopSlot
    {
        public Button button; // slot có button click
        public Image itemImage;
        public TextMeshProUGUI itemCostText;
        public GameObject squareSelected;
        public int cost;
        public string itemID;
    }

    public ShopSlot[] slots;
    public Button buyButton;
    public Button exitButton;

    private int currentIndex = -1;
    private PlayerStats playerStats;

    void Start()
    {
        playerStats = FindAnyObjectByType<PlayerStats>();

        // gán sự kiện click cho từng slot
        for (int i = 0; i < slots.Length; i++)
        {
            int index = i; // tránh capture bug
            slots[i].button.onClick.AddListener(() => SelectSlot(index));
            slots[i].squareSelected.SetActive(false); // tắt highlight ban đầu
        }

        buyButton.onClick.AddListener(BuyCurrentItem);
        exitButton.onClick.AddListener(CloseShop);
    }

    void SelectSlot(int index)
    {
        // tắt selected tất cả
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].squareSelected.SetActive(false);
        }

        // bật selected cho slot hiện tại
        slots[index].squareSelected.SetActive(true);
        currentIndex = index;
    }

    void BuyCurrentItem()
    {
        if (currentIndex < 0) return; // chưa chọn gì

        ShopSlot slot = slots[currentIndex];
        if (playerStats.coins >= slot.cost)
        {
            playerStats.coins -= slot.cost;

            // xử lý item
            switch (slot.itemID)
            {
                case "HP":
                    playerStats.HPpotionQty++;
                    break;
                case "MP":
                    playerStats.MPpotionQty++;
                    break;
            }

            playerStats.SendMessage("UpdateUI");
            Debug.Log("Đã mua: " + slot.itemID);
        }
        else
        {
            Debug.Log("Không đủ tiền!");
        }
    }

    void CloseShop()
    {
        gameObject.SetActive(false);
    }
}
