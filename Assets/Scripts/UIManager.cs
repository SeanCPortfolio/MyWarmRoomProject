using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    [Header("Stats Text")]
    public TextMeshProUGUI fuelText;
    public TextMeshProUGUI temperatureText;
    public TextMeshProUGUI foodText;
    public TextMeshProUGUI batteryText;
    [Header("Night Progress")]
    public Slider nightProgressBar;
    [Header("Event Panel")]
    public GameObject eventPanel;
    public TextMeshProUGUI eventText;
    [Header("Screens")]
    public GameObject roomBackground;
    public GameObject statsPanel;
    public GameObject gameOverScreen;
    public GameObject winScreen;
    public GameObject homeScreen;
    public Image dimPanel;
    void Awake()
    {
        Instance = this;
    }
    void Update()
    {
        if (!GameManager.Instance.gameActive) return;
        UpdateStats();
        UpdateNightProgress();
        UpdateDimEffect();
    }
    void UpdateStats()
    {
        fuelText.text = "Fuel%: " + Mathf.RoundToInt(GameManager.Instance.fuel);
        temperatureText.text = "Temp: " + Mathf.RoundToInt(GameManager.Instance.temperature) + "°C";
        foodText.text = "Hunger: " + Mathf.RoundToInt(GameManager.Instance.food);
        batteryText.text = "Battery%: " + Mathf.RoundToInt(GameManager.Instance.battery);
    }
    void UpdateNightProgress()
    {
        nightProgressBar.value = GameManager.Instance.timeElapsed / GameManager.Instance.nightDuration;
    }
    void UpdateDimEffect()
    {
        float batteryNormalized = GameManager.Instance.battery / 100f;
        float dimAlpha = Mathf.Lerp(0.85f, 0f, batteryNormalized);
        Color dimColor = new Color(0f, 0f, 0f, dimAlpha);
        dimPanel.color = dimColor;
    }
    public void ShowGameOverScreen()
    {
        roomBackground.SetActive(false);
        statsPanel.SetActive(false);
        eventPanel.SetActive(false);
        nightProgressBar.gameObject.SetActive(false);
        dimPanel.gameObject.SetActive(false);
        gameOverScreen.SetActive(true);
    }
    public void ShowWinScreen()
    {
        roomBackground.SetActive(false);
        statsPanel.SetActive(false);
        eventPanel.SetActive(false);
        nightProgressBar.gameObject.SetActive(false);
        dimPanel.gameObject.SetActive(false);
        winScreen.SetActive(true);
    }
    public void StartGame()
    {
        homeScreen.SetActive(false);
        roomBackground.SetActive(true);
        statsPanel.SetActive(true);
        nightProgressBar.gameObject.SetActive(true);
        eventPanel.SetActive(false);
        dimPanel.gameObject.SetActive(true);
        GameManager.Instance.StartGame();
    }
    public void RetryGame()
    {
        gameOverScreen.SetActive(false);
        winScreen.SetActive(false);
        roomBackground.SetActive(true);
        statsPanel.SetActive(true);
        nightProgressBar.gameObject.SetActive(true);
        eventPanel.SetActive(false);
        dimPanel.gameObject.SetActive(true);
        GameManager.Instance.StartGame();
    }
}