using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class CountdownTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    [SerializeField] private float startTime = 60f;
    [SerializeField] private float maxTime = 300f; 

    [SerializeField] private bool startOnAwake = true;

    [Header("UI Reference")]
    [SerializeField] private TextMeshPro timerText;

    [Header("Window Timing")]
    [SerializeField] private float windowInterval = 5f;

    [SerializeField] private float windowHalfWidth = 0.25f;

    [Header("Cooldown Settings")]
    [SerializeField] private float hitCooldownDuration = 20f;

    [SerializeField] private float missCooldownDuration = 10f;

    [Header("Reward Tuning")]

    [SerializeField] private float baseRewardTime = 5f;

    [SerializeField] private float maxRewardTime = 120f; 

    [SerializeField] private float exponentialPower = 3f;

    private float currentTime;
    private bool isRunning = false;

    private int lastHandledWindowTarget = -1;

    private float cooldownUntil = -999f;

    private void Awake()
    {
        currentTime = Mathf.Min(startTime, maxTime);
        UpdateDisplay();

        if (startOnAwake)
            StartTimer();
    }

    private void Update()
    {
        if (!isRunning) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            isRunning = false;
            UpdateDisplay();
            return;
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            OnInteract();
        }

        UpdateDisplay();
    }


    private float GetClosestWindowCenter()
    {
        return Mathf.Round(currentTime / windowInterval) * windowInterval;
    }

    public bool IsInsideWindow()
    {
        float center = GetClosestWindowCenter();
        float offset = Mathf.Abs(currentTime - center);

        return offset <= windowHalfWidth;
    }

    public void OnInteract()
    {
        if (IsOnCooldown())
        {
            Debug.Log($"On Cooldown! Wait {GetCooldownRemaining():F1}s more.");
            return;
        }
        if (IsInsideWindow())
        {
            float center = GetClosestWindowCenter();
            int currentWindowTarget = Mathf.RoundToInt(center);

            if (currentWindowTarget == lastHandledWindowTarget)
            {
                Debug.Log($"Window at {center}s already handled!");
                return;
            }
            float reward = CalculateExponentialReward();

            lastHandledWindowTarget = currentWindowTarget;
            AddTime(reward);
            ApplyCooldown(hitCooldownDuration);

            Debug.Log($"SUCCESSFUL HIT! Time Left: {currentTime:F2}s / {maxTime}s | Full Reward Given: +{reward:F1}s");
        }
        else
        {
            ApplyCooldown(missCooldownDuration);
            Debug.Log($"MISS! Pressed outside window at {currentTime:F2}s. Locked out for {missCooldownDuration}s.");
        }
    }

    private float CalculateExponentialReward()
    {
        float proximityToZero = 1f - Mathf.Clamp01(currentTime / maxTime);
        float exponentialFactor = Mathf.Pow(proximityToZero, exponentialPower);
        return Mathf.Lerp(baseRewardTime, maxRewardTime, exponentialFactor);
    }

    private void ApplyCooldown(float duration)
    {
        cooldownUntil = Time.time + duration;
    }

    public bool IsOnCooldown() => Time.time < cooldownUntil;
    public float GetCooldownRemaining() => Mathf.Max(0f, cooldownUntil - Time.time);


    public void AddTime(float amount)
    {
        currentTime = Mathf.Min(maxTime, currentTime + amount);
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60f);
        float seconds = currentTime % 60f;
        timerText.text = string.Format("{0:00}:{1:00.00}", minutes, seconds);
    }

    public void StartTimer() => isRunning = true;
    public void PauseTimer() => isRunning = false;
}