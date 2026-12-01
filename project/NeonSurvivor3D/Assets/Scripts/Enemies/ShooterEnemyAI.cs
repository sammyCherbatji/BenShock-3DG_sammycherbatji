using UnityEngine;

public class ShooterEnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;
    public float preferredDistance = 8f;

    [Header("Enemy Separation")]
    public float separationRadius = 4f;
    public float separationStrength = 2f;

    [Header("Shooting")]
    public GameObject projectilePrefab;
    public float fireRate = 2f;
    public float projectileSpeed = 10f;

    private Transform player;
    private float nextFireTime;

    private void Start()
    {
        GameObject playerObject = GameObject.Find("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }

    private void Update()
    {
        if (player == null)
            return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance < 0.1f)
            return;

        direction.Normalize();

        Vector3 separation = GetSeparationDirection();

        Vector3 movementDirection = Vector3.zero;

        if (distance > preferredDistance + 1f)
        {
            movementDirection = direction;
        }
        else if (distance < preferredDistance - 1f)
        {
            movementDirection = -direction;
        }

        movementDirection += separation * separationStrength;

        if (movementDirection.sqrMagnitude > 0.01f)
        {
            movementDirection.Normalize();

            transform.position += movementDirection *
                moveSpeed * Time.deltaTime;
        }

        transform.rotation = Quaternion.LookRotation(direction);

        if (Time.time >= nextFireTime)
        {
            Shoot(direction);
            nextFireTime = Time.time + fireRate;
        }
    }

    private Vector3 GetSeparationDirection()
    {
        Vector3 separation = Vector3.zero;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            if (enemy == gameObject)
                continue;

            Vector3 difference = transform.position - enemy.transform.position;
            difference.y = 0f;

            float distance = difference.magnitude;

            if (distance > 0.01f && distance < separationRadius)
            {
                separation += difference.normalized *
                    (1f - distance / separationRadius);
            }
        }

        return separation;
    }

    private void Shoot(Vector3 direction)
    {
        if (projectilePrefab == null)
            return;

        Vector3 spawnPosition = transform.position + direction * 0.8f;

        GameObject projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.LookRotation(direction)
        );

        Projectile projectileScript = projectile.GetComponent<Projectile>();

        if (projectileScript != null)
        {
            projectileScript.isBossProjectile = true;
            projectileScript.damage = 15;
            projectileScript.speed = projectileSpeed;
            projectileScript.SetDirection(direction);
        }
    }
}