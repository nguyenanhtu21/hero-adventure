using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 12f;

    [Header("Climbing Settings")]
    public float climbSpeed = 3f;
    private bool isClimbing = false;
    private bool canClimb = false;
    private float verticalInput;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator animator;
    private bool isGrounded;
    private float moveInput;

    public PlayerAttack playerAttack;
    public PlayerStats playerStats;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (playerStats.IsDead()) return;

        // Lấy input ngang
        float pcInput = Input.GetAxisRaw("Horizontal");
        float mobileInput = 0;
        verticalInput = 0;

        if (MobileInput.Instance != null)
        {
            if (MobileInput.Instance.leftHeld) mobileInput = -1;
            if (MobileInput.Instance.rightHeld) mobileInput = 1;

            // Input lên xuống cho thang
            if (MobileInput.Instance.upHeld) verticalInput = 1;
            if (MobileInput.Instance.downHeld) verticalInput = -1;

            if (isGrounded && MobileInput.Instance.jumpPressed)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
        }

        moveInput = mobileInput != 0 ? mobileInput : pcInput;

        // Bắt đầu leo thang nếu chạm thang và ấn lên/xuống
        if (canClimb && verticalInput != 0)
        {
            isClimbing = true;
            rb.gravityScale = 0;
            animator.SetBool("isClimbing", true);
        }

        // Nếu không còn input leo hoặc rời thang
        if (!canClimb)
        {
            if (isClimbing)
            {
                isClimbing = false;
                rb.gravityScale = 1f;
                animator.SetBool("isClimbing", false);
            }
        }

        // Lật hướng
        if (moveInput > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0) transform.localScale = new Vector3(-1, 1, 1);

        // Nhảy bình thường nếu không leo
        if (!isClimbing && isGrounded && Input.GetButtonDown("Jump"))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // Attack
        if (Input.GetKeyDown(KeyCode.R))
            playerAttack.Attack();

        // Animation
        animator.SetFloat("speed", Mathf.Abs(moveInput));
    }

    void FixedUpdate()
    {
        if (playerStats.IsDead()) return;

        if (isClimbing)
        {
            rb.linearVelocity = new Vector2(moveInput * moveSpeed, verticalInput * climbSpeed);
        }
        else
        {
            rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        }

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ladder"))
        {
            canClimb = true; // Chạm thang, nhưng chưa leo
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ladder"))
        {
            canClimb = false;
            isClimbing = false;
            rb.gravityScale = 1f; // bật lại trọng lực
            animator.SetBool("isClimbing", false);
        }
    }
}
