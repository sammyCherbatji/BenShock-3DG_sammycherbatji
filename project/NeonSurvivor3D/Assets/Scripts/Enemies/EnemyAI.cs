using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float closeRangeSpeed = 4.5f;
    public float closeRange = 5f;
    public float turnSpeed = 8f;

    [Header("Player Spacing")]
    public float stoppingDistance = 2.2f;

    [Header("Enemy Separation")]
    public float separationRadius = 3.5f;
    public float separationStrength = 2f;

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

        Vector3 movementDirection = direction;

        if (distance > stoppingDistance)
        {
            movementDirection += separation * separationStrength;
        }
        else
        {
            movementDirection = separation;
        }

        if (movementDirection.sqrMagnitude > 0.01f)
        {
            movementDirection.Normalize();

            if (distance > stoppingDistance)
            {
                float currentSpeed = distance < closeRange
                    ? closeRangeSpeed
                    : moveSpeed;

                float movement = Mathf.Min(
                    currentSpeed * Time.deltaTime,
                    distance - stoppingDistance
                );

                transform.position += movementDirection * movement;
            }
            else
            {
                transform.position += movementDirection *
                    moveSpeed * Time.deltaTime;
            }
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime
        );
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