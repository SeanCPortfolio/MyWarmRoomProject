using UnityEngine;
using UnityEngine.UI;

public class LightFlicker : MonoBehaviour
{
    [Header("Flicker Settings")]
    public float minAlpha = 0.85f;
    public float maxAlpha = 1.0f;
    public float flickerSpeed = 3f;

    [Header("Temperature Color")]
    public Color warmColor = new Color(0.08f, 0.06f, 0.06f);
    public Color coldColor = new Color(0.06f, 0.06f, 0.15f);

    private Image roomImage;

    void Start()
    {
        roomImage = GetComponent<Image>();
    }

    void Update()
    {
        if (!GameManager.Instance.gameActive) return;

        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        float alpha = Mathf.Lerp(minAlpha, maxAlpha, noise);

        float tempNormalized = Mathf.InverseLerp(-20f, 30f, GameManager.Instance.temperature);
        Color targetColor = Color.Lerp(coldColor, warmColor, tempNormalized);
        targetColor.a = alpha;

        roomImage.color = targetColor;
    }
}