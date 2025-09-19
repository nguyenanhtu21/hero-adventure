using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChestNotification : MonoBehaviour
{
    [Header("UI References")]
    public Image iconImage;
    public TextMeshProUGUI amountText;
    public Button okButton;

    public void Setup(Sprite icon, int amount)
    {
        iconImage.sprite = icon;
        amountText.text = "x" + amount;

        okButton.onClick.AddListener(CloseNotification);
    }

    void CloseNotification()
    {
        Destroy(gameObject);
    }
}
