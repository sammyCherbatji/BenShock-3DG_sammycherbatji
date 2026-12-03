using System.Collections;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class BossShockwaveVisual : MonoBehaviour
{
    [Header("Ring Settings")]
    public int segments = 96;
    public float startRadius = 0.5f;
    public float maxRadius = 5f;
    public float duration = 0.9f;
    public float height = 0.08f;

    [Header("Appearance")]
    public float ringWidth = 0.3f;

    private LineRenderer lineRenderer;
    private Coroutine activeAnimation;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.useWorldSpace = false;
        lineRenderer.loop = true;
        lineRenderer.positionCount = segments;
        lineRenderer.widthMultiplier = ringWidth;
        lineRenderer.enabled = false;

        DrawRing(startRadius);
    }

    private void DrawRing(float radius)
    {
        for (int i = 0; i < segments; i++)
        {
            float angle = (float)i / segments * Mathf.PI * 2f;

            Vector3 point = new Vector3(
                Mathf.Cos(angle) * radius,
                0f,
                Mathf.Sin(angle) * radius
            );

            lineRenderer.SetPosition(i, point);
        }
    }

    public void PlayShockwave(Vector3 centre)
    {
        if (activeAnimation != null)
            StopCoroutine(activeAnimation);

        activeAnimation = StartCoroutine(AnimateShockwave(centre));
    }

    private IEnumerator AnimateShockwave(Vector3 centre)
    {
        transform.position = new Vector3(
            centre.x,
            height,
            centre.z
        );

        transform.rotation = Quaternion.identity;

        lineRenderer.enabled = true;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float progress = elapsed / duration;

            float radius = Mathf.Lerp(
                startRadius,
                maxRadius,
                progress
            );

            DrawRing(radius);

            float alpha = 1f - progress;

            Color ringColor = new Color(1f, 0.1f, 0.8f, alpha);

            lineRenderer.startColor = ringColor;
            lineRenderer.endColor = ringColor;

            elapsed += Time.deltaTime;
            yield return null;
        }

        lineRenderer.enabled = false;
        activeAnimation = null;
    }
}