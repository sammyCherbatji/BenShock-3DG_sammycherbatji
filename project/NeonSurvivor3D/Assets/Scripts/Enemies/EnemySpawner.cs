using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    public GameObject enemyPrefab;
    public GameObject shooterEnemyPrefab;
    public GameObject tankEnemyPrefab;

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
    public float minimumEnemySpacing = 5f;
    public int maxSpawnAttempts = 30;

    [Header("Difficulty")]
    public float spawnInterval = 3f;
    public float minimumSpawnInterval = 1f;
    public float difficultyIncreaseTime = 120f;

    public int maxEnemies = 10;
    public int maximumEnemyLimit = 18;

    [Header("Enemy Unlock Times")]
    public float shooterUnlockTime = 30f;
    public float tankUnlockTime = 60f;

    [Header("Wave Settings")]
    public float waveDuration = 30f;

    private float spawnTimer;
    private float elapsedTime;

    private void Update()
    {
        if (player == null)
            return;

        elapsedTime += Time.deltaTime;
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= GetCurrentSpawnInterval())
        {
            spawnTimer = 0f;

            if (GetEnemyCount() < GetCurrentEnemyLimit())
            {
                SpawnEnemy();
            }
        }
    }

    private int GetCurrentWave()
    {
        return Mathf.FloorToInt(elapsedTime / waveDuration) + 1;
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
        return GameObject.FindGameObjectsWithTag("Enemy").Length;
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

            if (Vector3.Distance(spawnPosition, player.position) < minSpawnDistance)
                continue;

            if (IsTooCloseToAnotherEnemy(spawnPosition))
                continue;

            GameObject enemy = Instantiate(
                prefab,
                spawnPosition,
                Quaternion.identity
            );

            enemy.tag = "Enemy";
            return;
        }
    }

    private bool IsTooCloseToAnotherEnemy(Vector3 position)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            Vector3 enemyPosition = enemy.transform.position;
            enemyPosition.y = position.y;

            if (Vector3.Distance(position, enemyPosition) < minimumEnemySpacing)
                return true;
        }

        return false;
    }

    private GameObject ChooseEnemyPrefab()
    {
        List<GameObject> availableEnemies = new List<GameObject>();
        List<int> weights = new List<int>();

        if (enemyPrefab != null)
        {
            availableEnemies.Add(enemyPrefab);
            weights.Add(6);
        }

        if (elapsedTime >= shooterUnlockTime && shooterEnemyPrefab != null)
        {
            availableEnemies.Add(shooterEnemyPrefab);
            weights.Add(3);
        }

        if (elapsedTime >= tankUnlockTime && tankEnemyPrefab != null)
        {
            availableEnemies.Add(tankEnemyPrefab);
            weights.Add(1);
        }

        if (availableEnemies.Count == 0)
            return null;

        int totalWeight = 0;

        foreach (int weight in weights)
            totalWeight += weight;

        int randomWeight = Random.Range(0, totalWeight);

        for (int i = 0; i < availableEnemies.Count; i++)
        {
            randomWeight -= weights[i];

            if (randomWeight < 0)
                return availableEnemies[i];
        }

        return availableEnemies[0];
    }
}