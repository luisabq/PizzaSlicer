

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfiniteEnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject meleeEnemyPrefab;
    [SerializeField] private GameObject rangedEnemyPrefab;
    [SerializeField] private GameObject ratEnemyPrefab;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 4f;
    [SerializeField] private int maxActiveEnemies = 10;
    [SerializeField] private float minimumPlayerDistance = 8f;

    [Header("Difficulty Scaling")]
    [SerializeField] private float difficultyInterval = 60f;

    [Header("Spawn Rate Scaling")]
    [SerializeField] private float spawnIntervalDecrease = 0.5f;
    [SerializeField] private float minimumSpawnInterval = 1.5f;

    [Header("Enemy Count Scaling")]
    [SerializeField] private int enemiesAddedPerLevel = 2;
    [SerializeField] private int maximumEnemyLimit = 30;

    [Header("Enemy Health Scaling")]
    [SerializeField] private float healthIncreasePerLevel = 0.1f;
    [SerializeField] private float maximumHealthMultiplier = 3f;

    [Header("Enemy XP Scaling")]
    [SerializeField] private float xpIncreasePerLevel = 0.1f;
    [SerializeField] private float maximumXpMultiplier = 3f;

    private Transform player;
    private List<GameObject> activeEnemies = new List<GameObject>();

    private float survivalTimer;
    private float currentSpawnInterval;
    private int currentDifficultyLevel;
    private int currentEnemyLimit;
    private float currentHealthMultiplier;
    private float currentXpMultiplier;

    private void Start()
    {
        //clears any level multipliers left over from the normal game so infinite mode only uses its own scaling
        LevelManager.ResetDifficulty();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogError("[INFINITE MODE] no player?");
            enabled = false;
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("[INFINITE MODE] no spawn points");
            enabled = false;
            return;
        }

        if (meleeEnemyPrefab == null ||
            rangedEnemyPrefab == null ||
            ratEnemyPrefab == null)
        {
            Debug.LogError("[INFINITE MODE] prefab missing");
            enabled = false;
            return;
        }

        currentSpawnInterval = spawnInterval;
        currentEnemyLimit = maxActiveEnemies;
        currentHealthMultiplier = 1f;
        currentXpMultiplier = 1f;

        StartCoroutine(SpawnEnemies());
    }

    private void Update()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);

        survivalTimer += Time.deltaTime;

        // Prevent division by zero if the interval is changed in the Inspector.
        float safeDifficultyInterval = Mathf.Max(1f, difficultyInterval);

        currentDifficultyLevel = Mathf.FloorToInt(
            survivalTimer / safeDifficultyInterval
        );

        currentSpawnInterval = Mathf.Max(
            minimumSpawnInterval,
            spawnInterval - (currentDifficultyLevel * spawnIntervalDecrease)
        );

        currentEnemyLimit = Mathf.Min(
            maximumEnemyLimit,
            maxActiveEnemies + (currentDifficultyLevel * enemiesAddedPerLevel)
        );

        currentHealthMultiplier = Mathf.Min(
            maximumHealthMultiplier,
            1f + (currentDifficultyLevel * healthIncreasePerLevel)
        );

        currentXpMultiplier = Mathf.Min(
            maximumXpMultiplier,
            1f + (currentDifficultyLevel * xpIncreasePerLevel)
        );
    }

    private IEnumerator SpawnEnemies()
    {
        while (true)
        {
            if (activeEnemies.Count < currentEnemyLimit)
            {
                SpawnRandomEnemy();
            }

            yield return new WaitForSeconds(currentSpawnInterval);
        }
    }

    private void SpawnRandomEnemy()
    {
        Transform spawnPoint = GetSpawnPoint();

        if (spawnPoint == null)
            return;

        GameObject selectedPrefab = GetRandomEnemyPrefab();

        GameObject enemy = Instantiate(
            selectedPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        //separate from other game mode.
        EnemyController meleeController = enemy.GetComponent<EnemyController>();
        if (meleeController != null)
        {
            meleeController.SetInfiniteModeHealthMultiplier(currentHealthMultiplier);
            meleeController.SetInfiniteModeXpMultiplier(currentXpMultiplier);
        }

        RangedEnemyController rangedController = enemy.GetComponent<RangedEnemyController>();
        if (rangedController != null)
        {
            rangedController.SetInfiniteModeHealthMultiplier(currentHealthMultiplier);
            rangedController.SetInfiniteModeXpMultiplier(currentXpMultiplier);
        }

        RatEnemyController ratController = enemy.GetComponent<RatEnemyController>();
        if (ratController != null)
        {
            ratController.SetInfiniteModeHealthMultiplier(currentHealthMultiplier);
            ratController.SetInfiniteModeXpMultiplier(currentXpMultiplier);
        }

        activeEnemies.Add(enemy);

        Debug.Log(
            $"[INFINITE MODE] poof! here comes {enemy.name}. " +
            $"Active enemies: {activeEnemies.Count}/{currentEnemyLimit} | " +
            $"Health multiplier: {currentHealthMultiplier:0.0}x"
        );
    }

    private GameObject GetRandomEnemyPrefab()
    {
        int randomIndex = Random.Range(0, 3);

        switch (randomIndex)
        {
            case 0:
                return meleeEnemyPrefab;

            case 1:
                return rangedEnemyPrefab;

            default:
                return ratEnemyPrefab;
        }
    }

    private Transform GetSpawnPoint()
    {
        for (int i = 0; i < 10; i++)
        {
            Transform candidate = spawnPoints[
                Random.Range(0, spawnPoints.Length)
            ];

            float distance = Vector3.Distance(
                candidate.position,
                player.position
            );

            if (distance >= minimumPlayerDistance)
                return candidate;
        }

        Debug.LogWarning(
            "[INFINITE MODE] no spawn far enough"
        );

        return null;
    }

    public int GetActiveEnemyCount()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);
        return activeEnemies.Count;
    }

    public int GetCurrentEnemyLimit()
    {
        return currentEnemyLimit;
    }

    public float GetSurvivalTime()
    {
        return survivalTimer;
    }
}
