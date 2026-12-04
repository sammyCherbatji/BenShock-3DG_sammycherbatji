using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    public GameObject enemyPrefab;
    public GameObject shooterEnemyPrefab;
    public GameObject tankEnemyPrefab;

    [Header("Boss")]
    public bool enableBossFight = true;
    public GameObject bossPrefab;
    public Vector3 bossSpawnPosition = new Vector3(0f, 0.8f, 12f);
    public Slider bossHealthSlider;
    public GameObject victoryPanel;
    public GameObject bossExplosionPrefab;
    
    [Header("Player")]
    public Transform player;

    [Header("Arena Boundaries")]
    public float minX = -22f;
    public float maxX = 22f;
    public float minZ = -22f;
    public float maxZ = 22f;
    public float spawnHeight = 1f;

    [Header("Spawn Distance")]
    public float minSpawnDistance = 10f;
    public float maxSpawnDistance = 20f;
    public float minimumEnemySpacing = 4f;
    public int maxSpawnAttempts = 30;

    [Header("Difficulty")]
    public float spawnInterval = 1.5f;
    public float minimumSpawnInterval = 0.5f;
    public float difficultyIncreaseTime = 60f;

    public int maxEnemies = 14;
    public int maximumEnemyLimit = 24;

    [Header("Enemy Unlock Times")]
    public float shooterUnlockTime = 10f;
    public float tankUnlockTime = 20f;

    [Header("Wave Settings")]
    public float waveDuration = 30f;

    private float spawnTimer;
    private float elapsedTime;
    private bool bossSpawned;

    private GameObject preloadedBoss;

    private readonly List<GameObject> activeEnemies = new List<GameObject>();

    private void Start()
    {
        if (bossHealthSlider != null)
            bossHealthSlider.gameObject.SetActive(false);

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        if (enableBossFight)
        {
            PreloadBoss();
        }
    }

    private void Update()
    {
        if (player == null || bossSpawned)
            return;

        elapsedTime += Time.deltaTime;

        if (enableBossFight && elapsedTime >= waveDuration * 4f)
        {
            StartBossFight();
            return;
        }

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= GetCurrentSpawnInterval())
        {
            spawnTimer = 0f;

            if (GetEnemyCount() < GetCurrentEnemyLimit())
                SpawnEnemy();
        }
    }

    private void PreloadBoss()
    {
        if (bossPrefab == null)
        {
            Debug.LogError("EnemySpawner: Boss prefab is not assigned!");
            return;
        }

        preloadedBoss = Instantiate(
            bossPrefab,
            bossSpawnPosition,
            Quaternion.identity
        );

        preloadedBoss.SetActive(false);

        BossHealth bossHealth = preloadedBoss.GetComponent<BossHealth>();
        if (bossHealth != null)
        {
            bossHealth.bossExplosionPrefab = bossExplosionPrefab;
        }

        if (bossHealth != null)
        {
            bossHealth.healthSlider = bossHealthSlider;
            bossHealth.victoryPanel = victoryPanel;
        }

        Debug.Log("Boss preloaded successfully.");
    }

    private float GetDifficultyProgress()
    {
        return Mathf.Clamp01(elapsedTime / difficultyIncreaseTime);
    }

    private float GetCurrentSpawnInterval()
    {
        return Mathf.Lerp(
            spawnInterval,
            minimumSpawnInterval,
            GetDifficultyProgress()
        );
    }

    private int GetCurrentEnemyLimit()
    {
        return Mathf.RoundToInt(
            Mathf.Lerp(maxEnemies, maximumEnemyLimit, GetDifficultyProgress())
        );
    }

    private int GetEnemyCount()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);
        return activeEnemies.Count;
    }

    private void StartBossFight()
    {
        bossSpawned = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(
                AudioManager.Instance.bossMusic
            );
        }

        foreach (GameObject enemy in activeEnemies)
        {
            if (enemy != null)
                Destroy(enemy);
        }

        activeEnemies.Clear();

        if (preloadedBoss == null)
        {
            Debug.LogError("EnemySpawner: Preloaded boss is missing!");
            return;
        }

        preloadedBoss.transform.position = bossSpawnPosition;
        preloadedBoss.SetActive(true);

        if (bossHealthSlider != null)
            bossHealthSlider.gameObject.SetActive(true);

        Debug.Log("WAVE 5: BOSS FIGHT STARTED!");
    }

    private void SpawnEnemy()
    {
        GameObject prefab = ChooseEnemyPrefab();

        if (prefab == null)
            return;

        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            Vector2 randomDirection = Random.insideUnitCircle;

            if (randomDirection.sqrMagnitude < 0.01f)
                continue;

            randomDirection.Normalize();

            float distance = Random.Range(
                minSpawnDistance,
                maxSpawnDistance
            );

            Vector3 spawnPosition = player.position + new Vector3(
                randomDirection.x * distance,
                0f,
                randomDirection.y * distance
            );

            spawnPosition.x = Mathf.Clamp(spawnPosition.x, minX, maxX);
            spawnPosition.z = Mathf.Clamp(spawnPosition.z, minZ, maxZ);
            spawnPosition.y = spawnHeight;

            if (Vector3.Distance(spawnPosition, player.position)
                < minSpawnDistance)
                continue;

            if (IsTooCloseToAnotherEnemy(spawnPosition))
                continue;

            GameObject enemy = Instantiate(
                prefab,
                spawnPosition,
                Quaternion.identity
            );

            enemy.tag = "Enemy";
            activeEnemies.Add(enemy);

            return;
        }
    }

    private bool IsTooCloseToAnotherEnemy(Vector3 position)
    {
        foreach (GameObject enemy in activeEnemies)
        {
            if (enemy == null)
                continue;

            Vector3 enemyPosition = enemy.transform.position;
            enemyPosition.y = position.y;

            if (Vector3.Distance(position, enemyPosition)
                < minimumEnemySpacing)
                return true;
        }

        return false;
    }

    private GameObject ChooseEnemyPrefab()
    {
        int normalWeight = enemyPrefab != null ? 4 : 0;

        int shooterWeight =
            elapsedTime >= shooterUnlockTime && shooterEnemyPrefab != null
            ? 3 : 0;

        int tankWeight =
            elapsedTime >= tankUnlockTime && tankEnemyPrefab != null
            ? 3 : 0;

        int totalWeight = normalWeight + shooterWeight + tankWeight;

        if (totalWeight == 0)
            return null;

        int randomWeight = Random.Range(0, totalWeight);

        if (randomWeight < normalWeight)
            return enemyPrefab;

        randomWeight -= normalWeight;

        if (randomWeight < shooterWeight)
            return shooterEnemyPrefab;

        return tankEnemyPrefab;
    }
}