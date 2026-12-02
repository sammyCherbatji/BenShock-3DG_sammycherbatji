using UnityEngine;

public class BossAI : MonoBehaviour
{
    [Header("Phase 1 - Ranged")]
    public float preferredDistance = 14f;
    public float retreatSpeed = 2f;

    [Header("Arena Boundaries")]
    public float minX = -21f;
    public float maxX = 21f;
    public float minZ = -21f;
    public float maxZ = 21f;

    [Header("Phase 2 - Charge")]
    public float chargeSpeed = 6f;
    public float stoppingDistance = 2.5f;
    public float turnSpeed = 8f;

    [Header("Close Range Attack")]
    public BossShockwaveVisual shockwaveVisual;
    public float attackRange = 3f;
    public float attackCooldown = 4f;
    public int attackDamage = 50;

    private Transform player;
    private BossHealth bossHealth;
    private BossShooting bossShooting;

    private float nextAttackTime;
    private bool phaseTwo = false;

    private void Start()
    {
        GameObject playerObject = GameObject.Find("Player");

        if (playerObject != null)
            player = playerObject.transform;
        else
            Debug.LogError("BossAI: Could not find Player!");

        bossHealth = GetComponent<BossHealth>();
        bossShooting = GetComponent<BossShooting>();

        if (shockwaveVisual == null)
            shockwaveVisual = GetComponentInChildren<BossShockwaveVisual>(true);

        if (bossHealth == null)
            Debug.LogError("BossAI: BossHealth component is missing!");

        if (bossShooting == null)
            Debug.LogWarning("BossAI: BossShooting component is missing!");

        if (shockwaveVisual == null)
            Debug.LogWarning("BossAI: BossShockwaveVisual was not found!");
    }

    private void Update()
    {
        if (player == null || bossHealth == null)
            return;

        if (!phaseTwo && bossHealth.IsBelowHalfHealth)
        {
            phaseTwo = true;

            if (bossShooting != null)
                bossShooting.enabled = false;

            Debug.Log("BOSS PHASE TWO! CHARGE ATTACK!");
        }

        if (phaseTwo)
            PhaseTwo();
        else
            PhaseOne();
    }

    private void PhaseOne()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance < preferredDistance && distance > 0.1f)
        {
            Vector3 retreatDirection = -direction.normalized;

            Vector3 newPosition = transform.position +
                retreatDirection * retreatSpeed * Time.deltaTime;

            newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
            newPosition.z = Mathf.Clamp(newPosition.z, minZ, maxZ);

            transform.position = newPosition;
        }
    }

    private void PhaseTwo()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance > 0.1f)
        {
            direction.Normalize();

            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );

            if (distance > stoppingDistance)
            {
                Vector3 newPosition = transform.position +
                    direction * chargeSpeed * Time.deltaTime;

                newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
                newPosition.z = Mathf.Clamp(newPosition.z, minZ, maxZ);

                transform.position = newPosition;
            }
        }

        if (distance <= attackRange && Time.time >= nextAttackTime)
        {
            PerformCloseAttack();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void PerformCloseAttack()
    {
        if (shockwaveVisual != null)
            shockwaveVisual.PlayShockwave(transform.position);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                AudioManager.Instance.bossShockwave
            );
        }

        PlayerHealth playerHealth =
            player.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
            playerHealth.TakeDamage(attackDamage);

        Debug.Log("BOSS SHOCKWAVE ATTACK!");
    }
}