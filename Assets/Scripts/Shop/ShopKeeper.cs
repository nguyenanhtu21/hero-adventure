using UnityEngine;

public class ShopKeeper : MonoBehaviour
{
    public GameObject arrowIndicator;   // mũi tên trỏ đầu NPC
    public GameObject shopUI;           // panel shop

    private bool canOpenShop = false;

    void Start()
    {
        if (arrowIndicator != null)
            arrowIndicator.SetActive(false);

        if (shopUI != null)
            shopUI.SetActive(false);
    }

    void Update()
    {
        if (canOpenShop)
        {
            // PC Input
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                OpenShop();
            }

            // Mobile Input
            if (MobileInput.Instance != null && MobileInput.Instance.interacted)
            {
                OpenShop();
                MobileInput.Instance.interacted = false;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canOpenShop = true;
            if (arrowIndicator != null) arrowIndicator.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canOpenShop = false;
            if (arrowIndicator != null) arrowIndicator.SetActive(false);
        }
    }

    void OpenShop()
    {
        if (shopUI != null)
        {
            shopUI.SetActive(true);
            if (arrowIndicator != null) arrowIndicator.SetActive(false);
        }
        Time.timeScale = 0f;
    }

    public void CloseShop()
    {
        if (shopUI != null)
            shopUI.SetActive(false);

        Time.timeScale = 1f;
    }
}
