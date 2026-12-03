using UnityEngine;

public class DroneFollow : MonoBehaviour
{
    [Header("Follow Settings")]
    public Transform player;
    public Vector3 followOffset = new Vector3(2f, 0.8f, -2f);
    public float followSpeed = 5f;

    [Header("Hover Settings")]
    public float hoverHeight = 0.3f;
    public float hoverSpeed = 2f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;

        if (player == null)
        {
            GameObject playerObject = GameObject.Find("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }
    }

    private void Update()
    {
        if (player == null)
            return;

        float hover = Mathf.Sin(Time.time * hoverSpeed) * hoverHeight;

        Vector3 targetPosition =
            player.position + followOffset;

        targetPosition.y += hover;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            followSpeed * Time.deltaTime
        );
    }
}