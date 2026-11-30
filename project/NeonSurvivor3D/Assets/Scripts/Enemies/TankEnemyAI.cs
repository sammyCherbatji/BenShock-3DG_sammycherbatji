using UnityEngine;

public class TankEnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1.2f;
    public float stoppingDistance = 2.8f;

    [Header("Enemy Separation")]
    public float separationRadius = 4f;
    public float separationStrength = 2f;

    [Header("Health")]
    public int maxHealth = 8;

    private Transform player;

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

        if (distance > stoppingDistance)
            movementDirection = direction;

        movementDirection += separation * separationStrength;

        if (movementDirection.sqrMagnitude > 0.01f)
        {
            movementDirection.Normalize();

            transform.position += movementDirection *
                moveSpeed * Time.deltaTime;
        }

        transform.rotation = Quaternion.LookRotation(direction);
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
}