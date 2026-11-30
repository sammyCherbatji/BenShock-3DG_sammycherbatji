using UnityEngine;

public class EngineGlow : MonoBehaviour
{
    [Header("Engine Glow")]
    public Renderer[] engineRenderers;
    public float normalEmission = 50f;
    public float boostEmission = 100f;
    public float pulseSpeed = 10f;

    [Header("Engine Size")]
    public float glowSizeMultiplier = 1.8f;

    [Header("Movement Detection")]
    public Rigidbody playerRigidbody;
    public float movementThreshold = 0.5f;

    private Material[] engineMaterials;
    private Vector3[] originalScales;

    private void Start()
    {
        originalScales = new Vector3[engineRenderers.Length];

        int materialCount = 0;

        for (int i = 0; i < engineRenderers.Length; i++)
        {
            Renderer engineRenderer = engineRenderers[i];

            if (engineRenderer == null)
                continue;

            originalScales[i] = engineRenderer.transform.localScale;
            engineRenderer.transform.localScale =
                originalScales[i] * glowSizeMultiplier;

            materialCount += engineRenderer.materials.Length;
        }

        engineMaterials = new Material[materialCount];

        int index = 0;

        foreach (Renderer engineRenderer in engineRenderers)
        {
            if (engineRenderer == null)
                continue;

            foreach (Material material in engineRenderer.materials)
            {
                engineMaterials[index] = material;
                material.EnableKeyword("_EMISSION");
                index++;
            }
        }
    }

    private void Update()
    {
        bool isMoving = playerRigidbody != null &&
            playerRigidbody.linearVelocity.magnitude > movementThreshold;

        float targetEmission = isMoving
            ? boostEmission
            : normalEmission;

        float pulse = Mathf.Sin(Time.time * pulseSpeed) * 10f;
        float emission = Mathf.Max(0f, targetEmission + pulse);

        foreach (Material material in engineMaterials)
        {
            if (material != null &&
                material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");

                material.SetColor(
                    "_EmissionColor",
                    new Color(0f, 1f, 1f) * emission
                );
            }
        }
    }
}