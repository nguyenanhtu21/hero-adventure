using UnityEngine;

public class MobileInput : MonoBehaviour
{
    public static MobileInput Instance;

    [HideInInspector] public bool leftHeld;
    [HideInInspector] public bool rightHeld;
    [HideInInspector] public bool upHeld;
    [HideInInspector] public bool downHeld;
    [HideInInspector] public bool jumpPressed;
    [HideInInspector] public bool attackPressed;
    [HideInInspector] public bool openChestPressed;
    [HideInInspector] public bool interacted;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    //  Di chuyển ngang
    public void OnLeftDown() => leftHeld = true;
    public void OnLeftUp() => leftHeld = false;

    public void OnRightDown() => rightHeld = true;
    public void OnRightUp() => rightHeld = false;

    //  Di chuyển dọc
    public void OnUpDown() => upHeld = true;
    public void OnUpUp() => upHeld = false;

    public void OnDownDown() => downHeld = true;
    public void OnDownUp() => downHeld = false;

    //  Nhảy
    public void OnJump()
    {
        jumpPressed = true;
        Invoke(nameof(ResetJump), 0.1f);
    }
    void ResetJump() => jumpPressed = false;

    //  Tấn công
    public void OnAttack()
    {
        attackPressed = true;
        Invoke(nameof(ResetAttack), 0.1f);
    }
    void ResetAttack() => attackPressed = false;

    //  Mở rương
    public void OnOpenChest()
    {
        openChestPressed = true;
        Invoke(nameof(ResetOpenChest), 0.1f);
    }
    void ResetOpenChest() => openChestPressed = false;

    public void OnInteract()
    {
        interacted = true;
        Invoke(nameof(ResetInteract), 0.1f);
    }

    void ResetInteract() => interacted = false;
}
