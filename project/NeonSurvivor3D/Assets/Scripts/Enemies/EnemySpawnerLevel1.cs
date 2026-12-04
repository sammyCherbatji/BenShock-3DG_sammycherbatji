using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class EnemySpawnerLevel1 : MonoBehaviour
{
    [Header("Enemy Prefab")]
    public GameObject enemyPrefab;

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
    public float minimumEnemySpacing = 3f;
    public int maxSpawnAttempts = 30;

    [Header("Difficulty")]
    public float spawnInterval = 2.5f;
    public float minimumSpawnInterval = 1f;
    public float difficultyIncreaseTime = 30f;

    public int maxEnemies = 8;
    public int maximumEnemyLimit = 16;

    [Header("Level Completion")]
    public float levelDuration = 60f;
    public GameObject victoryPanel;

    [Header("Countdown Timer")]
    public TMP_Text countdownText;

    private float spawnTimer;
    private float elapsedTime;
    private bool levelCompleted;

    private readonly List<GameObject> activeEnemies =
        new List<GameObject>();

    private void Start()
    {
        Time.timeScale = 1f;

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        UpdateCountdown(levelDuration);

        if (enemyPrefab == null)
            Debug.LogError("Level 1: Enemy prefab is missing!");

        if (player == null)
            Debug.LogError("Level 1: Player reference is missing!");

        if (countdownText == null)
            Debug.LogError("Level 1: Countdown Text is missing!");
    }

    private void Update()
    {
        if (levelCompleted || player == null || enemyPrefab == null)
            return;

        elapsedTime += Time.deltaTime;

        float remainingTime = Mathf.Max(
            0f, levelDuration - elapsedTime
        );

        UpdateCountdown(remainingTime);

        if (elapsedTime >= levelDuration)
        {
            CompleteLevel();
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

    private void UpdateCountdown(float remainingTime)
    {
        if (countdownText != null)
        {
            countdownText.text =
                "TIME: " + Mathf.CeilToInt(remainingTime);
        }
    }

    private float GetDifficultyProgress()
    {
        return Mathf.Clamp01(
            elapsedTime / difficultyIncreaseTime
        );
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
            Mathf.Lerp(
                maxEnemies,
                maximumEnemyLimit,
                GetDifficultyProgress()
            )
        );
    }

    private int GetEnemyCount()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);
        return activeEnemies.Count;
    }

    private void SpawnEnemy()
    {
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

            spawnPosition.x = Mathf.Clamp(
                spawnPosition.x, minX, maxX
            );

            spawnPosition.z = Mathf.Clamp(
                spawnPosition.z, minZ, maxZ
            );

            spawnPosition.y = spawnHeight;

            if (Vector3.Distance(spawnPosition, player.position)
                < minSpawnDistance)
                continue;

            if (IsTooCloseToAnotherEnemy(spawnPosition))
                continue;

            GameObject enemy = Instantiate(
                enemyPrefab,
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

    private void CompleteLevel()
    {
        levelCompleted = true;

        foreach (GameObject enemy in activeEnemies)
        {
            if (enemy != null)
                Destroy(enemy);
        }

        activeEnemies.Clear();

        UpdateCountdown(0f);

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("LEVEL 1 COMPLETE!");
    }
}