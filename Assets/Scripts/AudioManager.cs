using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource windSound;
    public AudioSource fireSound;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (!GameManager.Instance.gameActive) return;

        if (GameManager.Instance.fuel <= 0f)
        {
            if (fireSound.isPlaying)
            {
                fireSound.Stop();
            }
        }
        else
        {
            if (!fireSound.isPlaying)
            {
                fireSound.Play();
            }
        }

        float batteryNormalized = GameManager.Instance.battery / 100f;
        windSound.volume = Mathf.Lerp(0.6f, 0.3f, batteryNormalized);
    }

    public void StopAll()
    {
        windSound.Stop();
        fireSound.Stop();
    }

    public void StartAll()
    {
        windSound.Play();
        fireSound.Play();
    }
}