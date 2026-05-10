using UnityEngine;

public class EventManager : MonoBehaviour
{
    public static EventManager Instance;

    [Header("Event Settings")]
    public float minTimeBetweenEvents = 30f;
    public float maxTimeBetweenEvents = 60f;
    private float nextEventTime;

    private string[] events = new string[]
    {
        "The heater has failed! Fuel is draining faster!",
        "A window has cracked! Temperature is dropping!",
        "The lights have gone out! Battery is draining!",
        "You hear howling winds outside...",
        "The fire is getting low! Add more fuel!",
        "You feel yourself getting hungry...",
        "The storm is getting worse outside!"
    };

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        SetNextEventTime();
    }

    void Update()
    {
        if (!GameManager.Instance.gameActive) return;

        if (Time.time >= nextEventTime)
        {
            TriggerRandomEvent();
            SetNextEventTime();
        }
    }

    void SetNextEventTime()
    {
        nextEventTime = Time.time + Random.Range(minTimeBetweenEvents, maxTimeBetweenEvents);
    }

    void TriggerRandomEvent()
    {
        int randomIndex = Random.Range(0, events.Length);
        string selectedEvent = events[randomIndex];

        UIManager.Instance.eventPanel.SetActive(true);
        UIManager.Instance.eventText.text = "WARNING: " + selectedEvent;

        ApplyEventEffect(randomIndex);
    }

    void ApplyEventEffect(int eventIndex)
    {
        switch (eventIndex)
        {
            case 0:
                GameManager.Instance.fuel -= 20f;
                break;
            case 1:
                GameManager.Instance.temperature -= 5f;
                break;
            case 2:
                GameManager.Instance.battery -= 25f;
                break;
            case 3:
                break;
            case 4:
                GameManager.Instance.fuel -= 10f;
                break;
            case 5:
                GameManager.Instance.food -= 15f;
                break;
            case 6:
                GameManager.Instance.temperature -= 3f;
                break;
        }
    }

    public void DismissEvent()
    {
        UIManager.Instance.eventPanel.SetActive(false);
    }
}