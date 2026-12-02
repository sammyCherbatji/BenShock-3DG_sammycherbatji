using UnityEngine;

public class BossShooting : MonoBehaviour
{
    [Header("Shooting")]
    public GameObject projectilePrefab;
    public Transform player;

    public float fireRate = 2f;
    public float projectileSpeed = 12f;
    public int projectileDamage = 35;

    private float nextFireTime;

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.Find("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }
    }

    private void Update()
    {
        if (player == null || projectilePrefab == null)
            return;

        if (Time.time >= nextFireTime)
        {
            ShootAtPlayer();
            nextFireTime = Time.time + fireRate;
        }
    }

    private void ShootAtPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        direction.Normalize();

        Vector3 spawnPosition =
            transform.position + direction * 2f;

        spawnPosition.y = transform.position.y;

        GameObject projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                AudioManager.Instance.bossShoot
            );
        }

        Projectile projectileScript =
            projectile.GetComponent<Projectile>();

        if (projectileScript != null)
        {
            projectileScript.speed = projectileSpeed;
            projectileScript.damage = projectileDamage;
            projectileScript.isBossProjectile = true;
            projectileScript.SetDirection(direction);
        }
    }
}