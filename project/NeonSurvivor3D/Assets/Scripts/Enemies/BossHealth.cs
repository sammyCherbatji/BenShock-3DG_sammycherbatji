using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    [Header("Boss Health")]
    public int maxHealth = 100;
    public Slider healthSlider;
    public GameObject victoryPanel;

    [Header("Boss Destruction")]
    public GameObject bossExplosionPrefab;
    public float explosionLifetime = 4f;

    public bool IsBelowHalfHealth =>
        currentHealth <= maxHealth * 0.5f;

    private int currentHealth;
    private bool defeated = false;

    private void Start()
    {
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    public void TakeDamage(int damage)
    {
        if (defeated) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        if (currentHealth <= 0)
            DefeatBoss();
    }

    public float GetHealthPercentage()
    {
        return (float)currentHealth / maxHealth * 100f;
    }


    private void DefeatBoss()
    {
        defeated = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                AudioManager.Instance.bossDefeat
            );
        }

        if (bossExplosionPrefab != null)
        {
            GameObject explosion = Instantiate(
                bossExplosionPrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(explosion, explosionLifetime);
        }

        foreach (Renderer bossRenderer in GetComponentsInChildren<Renderer>())
        {
            bossRenderer.enabled = false;
        }

        if (healthSlider != null)
            healthSlider.gameObject.SetActive(false);

        StartCoroutine(VictorySequence());
    }


    private System.Collections.IEnumerator VictorySequence()
    {
        yield return new WaitForSeconds(1.5f);

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("VICTORY! GAME PAUSED!");

        Destroy(gameObject);
    }
}