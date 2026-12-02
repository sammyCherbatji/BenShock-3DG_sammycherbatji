using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Enemy Settings")]
    public int maxHealth = 3;
    public int scoreValue = 100;

    [Header("Destruction Effect")]
    public GameObject destructionEffect;

    private int currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(scoreValue);
        }

        if (destructionEffect != null)
        {
            GameObject effect = Instantiate(
                destructionEffect,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, 3f);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                AudioManager.Instance.enemyExplosion
            );
        }

        Destroy(gameObject);
    }
}