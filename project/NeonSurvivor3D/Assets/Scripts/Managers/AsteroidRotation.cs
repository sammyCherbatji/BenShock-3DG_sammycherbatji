using UnityEngine;

public class AsteroidRotation : MonoBehaviour
{
    [Header("Rotation")]
    public Vector3 rotationSpeed = new Vector3(10f, 20f, 5f);

    [Header("Floating Movement")]
    public float driftAmount = 0.5f;
    public float driftSpeed = 0.3f;
    public float bobAmount = 0.2f;

    private Vector3 startPosition;
    private float randomOffset;

    private void Start()
    {
        startPosition = transform.position;
        randomOffset = Random.Range(0f, 100f);
    }

    private void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);

        float movementX =
            Mathf.Sin(Time.time * driftSpeed + randomOffset) * driftAmount;

        float movementZ =
            Mathf.Cos(Time.time * driftSpeed + randomOffset) * driftAmount;

        float movementY =
            Mathf.Sin(Time.time * driftSpeed + randomOffset) * bobAmount;

        transform.position = startPosition +
            new Vector3(movementX, movementY, movementZ);
    }
}