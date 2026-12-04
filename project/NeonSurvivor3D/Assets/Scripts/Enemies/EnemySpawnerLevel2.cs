using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class EnemySpawnerLevel2 : MonoBehaviour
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
    public float minSpawnDistance = 8f;
    public float maxSpawnDistance = 20f;
    public float minimumEnemySpacing = 3f;
    public int maxSpawnAttempts = 30;

    [Header("Difficulty")]
    public float spawnInterval = 2.5f;
    public float minimumSpawnInterval = 0.8f;
    public float difficultyIncreaseTime = 45f;

    public int maxEnemies = 8;
    public int maximumEnemyLimit = 18;

    [Header("Enemy Unlock Times")]
    public float shooterUnlockTime = 15f;
    public float tankUnlockTime = 30f;

    [Header("Level Completion")]
    public float levelDuration = 90f;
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

        if (player == null)
            Debug.LogError("Level 2: Player is not assigned!");

        if (enemyPrefab == null)
            Debug.LogError("Level 2: Chaser prefab is not assigned!");

        if (shooterEnemyPrefab == null)
            Debug.LogError("Level 2: Shooter prefab is not assigned!");

        if (tankEnemyPrefab == null)
            Debug.LogError("Level 2: Tank prefab is not assigned!");

        if (countdownText == null)
            Debug.LogError("Level 2: Countdown Text is not assigned!");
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

    private GameObject ChooseEnemyPrefab()
    {
        int chaserWeight = 5;
        int shooterWeight = elapsedTime >= shooterUnlockTime ? 3 : 0;
        int tankWeight = elapsedTime >= tankUnlockTime ? 2 : 0;

        int totalWeight = chaserWeight + shooterWeight + tankWeight;
        int choice = Random.Range(0, totalWeight);

        if (choice < chaserWeight)
            return enemyPrefab;

        choice -= chaserWeight;

        if (choice < shooterWeight)
            return shooterEnemyPrefab;

        return tankEnemyPrefab;
    }

    private void SpawnEnemy()
    {
        GameObject prefab = ChooseEnemyPrefab();

        if (prefab == null)
            return;

        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            Vector2 direction = Random.insideUnitCircle;

            if (direction.sqrMagnitude < 0.01f)
                continue;

            direction.Normalize();

            float distance = Random.Range(
                minSpawnDistance,
                maxSpawnDistance
            );

            Vector3 position = player.position + new Vector3(
                direction.x * distance,
                0f,
                direction.y * distance
            );

            position.x = Mathf.Clamp(position.x, minX, maxX);
            position.z = Mathf.Clamp(position.z, minZ, maxZ);
            position.y = spawnHeight;

            if (Vector3.Distance(position, player.position)
                < minSpawnDistance)
                continue;

            if (IsTooCloseToAnotherEnemy(position))
                continue;

            GameObject enemy = Instantiate(
                prefab,
                position,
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

        Debug.Log("LEVEL 2 COMPLETE!");
    }
}