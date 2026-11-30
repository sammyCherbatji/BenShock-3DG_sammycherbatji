using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Camera Position")]
    public Vector3 offset = new Vector3(0f, 35f, -10f);
    public float smoothSpeed = 5f;

    [Header("Arena Boundaries")]
    public float minX = -25f;
    public float maxX = 25f;
    public float minZ = -25f;
    public float maxZ = 25f;

    private void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 targetPosition = player.position + offset;

        targetPosition.x = Mathf.Clamp(
            targetPosition.x, minX, maxX
        );

        targetPosition.z = Mathf.Clamp(
            targetPosition.z, minZ, maxZ
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}