using UnityEngine;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [Header("Survival Stats")]
    public float fuel = 100f;
    public float temperature = 20f;
    public float food = 100f;
    public float battery = 100f;
    [Header("Game Settings")]
    public float nightDuration = 300f;
    public float timeElapsed = 0f;
    public bool gameActive = false;
    [Header("Action Cooldowns")]
    public float actionCooldown = 15f;
    private float nextFireplaceTime = 0f;
    private float nextFoodTime = 0f;
    private float nextBatteryTime = 0f;
    void Awake()
    {
        Instance = this;
    }
    void Update()
    {
        if (!gameActive) return;
        timeElapsed += Time.deltaTime;
        DrainStats();
        if (timeElapsed >= nightDuration)
        {
            WinGame();
        }
    }
    void DrainStats()
    {
        fuel -= Time.deltaTime * 2f;
        food -= Time.deltaTime * 1f;
        battery -= Time.deltaTime * 1.5f;
        fuel = Mathf.Clamp(fuel, 0f, 100f);
        food = Mathf.Clamp(food, 0f, 100f);
        battery = Mathf.Clamp(battery, 0f, 100f);
        if (fuel <= 0f)
        {
            temperature -= Time.deltaTime * 3f;
        }
        else
        {
            temperature -= Time.deltaTime * 0.5f;
        }
        temperature = Mathf.Clamp(temperature, -20f, 30f);
        if (temperature <= -10f || food <= 0f)
        {
            LoseGame();
        }
    }
    public void StartGame()
    {
        gameActive = true;
        timeElapsed = 0f;
        fuel = 100f;
        temperature = 20f;
        food = 100f;
        battery = 100f;
        nextFireplaceTime = 0f;
        nextFoodTime = 0f;
        nextBatteryTime = 0f;
    }
    void WinGame()
    {
        gameActive = false;
        UIManager.Instance.ShowWinScreen();
    }
    void LoseGame()
    {
        gameActive = false;
        UIManager.Instance.ShowGameOverScreen();
    }
    public void AddFuel()
    {
        if (Time.time < nextFireplaceTime) return;
        fuel += 20f;
        fuel = Mathf.Clamp(fuel, 0f, 100f);
        temperature += 3f;
        temperature = Mathf.Clamp(temperature, -20f, 30f);
        nextFireplaceTime = Time.time + 5f;
    }
    public void EatFood()
    {
        if (Time.time < nextFoodTime) return;
        food += 20f;
        food = Mathf.Clamp(food, 0f, 100f);
        nextFoodTime = Time.time + actionCooldown;
    }
    public void ChargeBattery()
    {
        if (Time.time < nextBatteryTime) return;
        battery += 20f;
        battery = Mathf.Clamp(battery, 0f, 100f);
        nextBatteryTime = Time.time + actionCooldown;
    }
    public void StokeFire()
    {
        temperature += 3f;
        temperature = Mathf.Clamp(temperature, -20f, 30f);
    }
}