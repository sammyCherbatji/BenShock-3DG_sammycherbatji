using UnityEngine;

public class DroneShooting : MonoBehaviour
{
    [Header("Targeting")]
    public float detectionRange = 5f;
    public LayerMask enemyLayers;

    [Header("Shooting")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireRate = 1f;
    public float projectileSpeed = 20f;
    public int projectileDamage = 1;

    private float nextFireTime;
    private Transform currentTarget;

    private int damageUpgradeCount = 0;

    private void Update()
    {
        FindTarget();

        if (currentTarget != null && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    private void FindTarget()
    {
        Collider[] enemies = Physics.OverlapSphere(
            transform.position,
            detectionRange,
            enemyLayers
        );

        currentTarget = null;
        float closestDistance = detectionRange;

        foreach (Collider enemy in enemies)
        {
            if (enemy.GetComponentInParent<EnemyHealth>() == null)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                currentTarget = enemy.transform;
            }
        }
    }

    private void Shoot()
    {
        if (projectilePrefab == null || firePoint == null)
            return;

        Vector3 direction = currentTarget.position - firePoint.position;

        direction.Normalize();

        GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        Projectile projectileScript =
            projectile.GetComponent<Projectile>();

        if (projectileScript != null)
        {
            projectileScript.speed = projectileSpeed;
            projectileScript.damage = projectileDamage;
            projectileScript.isBossProjectile = false;
            projectileScript.SetDirection(direction);
        }
    }

    public void UpgradeDamage()
    {
        damageUpgradeCount++;

        if (damageUpgradeCount % 2 == 0)
        {
            projectileDamage += 1;
        }

        Debug.Log("DRONE DAMAGE UPGRADED!");
    }

    public void UpgradeFireRate()
    {
        fireRate = Mathf.Max(0.6f, fireRate - 0.2f);
        Debug.Log("DRONE FIRE RATE UPGRADED!");
    }

    public void UpgradeRange()
    {
        detectionRange += 3f;
        Debug.Log("DRONE RANGE UPGRADED!");
    }
}