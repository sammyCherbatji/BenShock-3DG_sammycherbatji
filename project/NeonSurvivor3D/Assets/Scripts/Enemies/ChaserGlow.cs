using UnityEngine;

public class ChaserGlow : MonoBehaviour
{
    [Header("Glow Settings")]
    public float normalIntensity = 1.5f;
    public float closeIntensity = 4f;
    public float normalPulseSpeed = 2f;
    public float closePulseSpeed = 8f;
    public float closeRange = 5f;

    private Transform player;
    private Material glowMaterial;

    private void Start()
    {
        GameObject playerObject = GameObject.Find("Player");

        if (playerObject != null)
            player = playerObject.transform;

        Renderer enemyRenderer = GetComponent<Renderer>();

        if (enemyRenderer != null)
        {
            glowMaterial = enemyRenderer.material;
            glowMaterial.EnableKeyword("_EMISSION");
        }
    }

    private void Update()
    {
        if (player == null || glowMaterial == null)
            return;

        float distance =
            Vector3.Distance(transform.position, player.position);

        float proximity = 1f - Mathf.Clamp01(distance / closeRange);

        float intensity = Mathf.Lerp(
            normalIntensity,
            closeIntensity,
            proximity
        );

        float pulseSpeed = Mathf.Lerp(
            normalPulseSpeed,
            closePulseSpeed,
            proximity
        );

        float pulse = 0.75f + Mathf.Sin(Time.time * pulseSpeed) * 0.25f;

        Color redGlow = new Color(1f, 0.05f, 0.05f);

        glowMaterial.SetColor(
            "_EmissionColor",
            redGlow * intensity * pulse
        );
    }

    private void OnDestroy()
    {
        if (glowMaterial != null)
            Destroy(glowMaterial);
    }
}