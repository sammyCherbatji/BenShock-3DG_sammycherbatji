using UnityEngine;

public class BossCorePulse : MonoBehaviour
{
    [Header("Normal Phase")]
    public float pulseSpeed = 2f;
    public float pulseAmount = 0.12f;

    [Header("Enraged Phase")]
    public float enragedPulseSpeed = 6f;
    public float enragedPulseAmount = 0.3f;

    private Vector3 originalScale;
    private BossHealth bossHealth;

    private void Start()
    {
        originalScale = transform.localScale;
        bossHealth = GetComponentInParent<BossHealth>();
    }

    private void Update()
    {
        bool enraged = bossHealth != null &&
            bossHealth.GetHealthPercentage() <= 50f;

        float currentSpeed = enraged
            ? enragedPulseSpeed
            : pulseSpeed;

        float currentAmount = enraged
            ? enragedPulseAmount
            : pulseAmount;

        float pulse = 1f +
            Mathf.Sin(Time.time * currentSpeed) * currentAmount;

        transform.localScale = originalScale * pulse;
    }
}