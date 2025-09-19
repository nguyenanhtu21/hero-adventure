using UnityEngine;

public class BeamLaser : MonoBehaviour
{
    [Header("Beam Settings")]
    public int damage = 40;
    public float growSpeed = 20f;   // tốc độ kéo dài
    public float maxLength = 8f;    // chiều dài tối đa
    public float duration = 0.5f;   // tồn tại bao lâu sau khi đạt max

    private float currentLength = 0f;
    private bool fullyGrown = false;

    private Transform beamTransform;

    void Start()
    {
        beamTransform = transform;
        beamTransform.localScale = new Vector3(0f, 1f, 1f);
    }

    void Update()
    {
        if (!fullyGrown)
        {
            // tăng dần chiều dài
            currentLength += growSpeed * Time.deltaTime;

            if (currentLength >= maxLength)
            {
                currentLength = maxLength;
                fullyGrown = true;
                Invoke(nameof(DestroyBeam), duration);
            }

            // chỉ thay đổi chiều X (beam dài ra)
            beamTransform.localScale = new Vector3(currentLength, 1f, 1f);
        }
    }

    void DestroyBeam()
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy")||other.CompareTag("Boss"))
        {
            EnemyHealth enemy = other.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.ChangeHealth(-damage);
            }
        }
    }
}
