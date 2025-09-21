using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Sources")]
    public AudioSource sfxSource;

    [Header("Clips")]
    public AudioClip attackClip;
    public AudioClip castSkillClip;
    public AudioClip openChestClip;
    public AudioClip changeMPHPClip;
    public AudioClip gameOverClip;
    public AudioClip attackHitClip;
     public AudioClip coinPickup;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;

        sfxSource.PlayOneShot(clip);
    }
}
