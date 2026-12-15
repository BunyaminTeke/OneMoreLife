using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{

    [Header("Spawn Settings")]
    [SerializeField] private EnemyMovements enemyMovements;
    [SerializeField] private float spawnMargin = 2f;
    [SerializeField] private float standardDeviation = 4.30f;
    [SerializeField] private float validPathRadius = 10f;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private float minSpawnInterval = 0.3f;
    [SerializeField] private float reduceSpawnInterval = 0.01f;

    private List<EnemyMovements> enemies = new List<EnemyMovements>();

    private float spawnTimer = 0f;
    [SerializeField] private GameManager gameManager;

    [SerializeField] private float maxSpawnInterval = 1f;
    [SerializeField] private float reviveIntervalBonus = 0.07f;

    private void Update()
    {

        if (!gameManager.IsGameRunning)
            return;

        HandleSpawning();
        HandleDifficulty();
    }

    private void HandleDifficulty()
    {
        spawnInterval -= reduceSpawnInterval * Time.deltaTime;
        spawnInterval = Mathf.Max(minSpawnInterval, spawnInterval);
    }

    private void HandleSpawning()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            SpawnEnemy();
            spawnTimer -= spawnInterval;
        }
    }
    private Vector3 GetSpawnPosition()
    {
        float randomAngle = Random.Range(0f, 2f * Mathf.PI);

        float spawnRadius = enemyMovements.DestroyDistance
                          - spawnMargin;

        Vector3 enemyPosition = new Vector3(
            spawnRadius * Mathf.Cos(randomAngle),
            0.5f,
            spawnRadius * Mathf.Sin(randomAngle)
        );

        return enemyPosition;
    }

    private Vector3 GetRandomGaussianPosition()
    {
        float uniform1 = Random.Range(0.000001f, 1f);
        float uniform2 = Random.Range(0f, 1f);
        
        float radius = Mathf.Sqrt(-2f * Mathf.Log(uniform1));
        float angle = 2f * Mathf.PI * uniform2;

        float normalX = radius * Mathf.Cos(angle);
        float normalZ = radius * Mathf.Sin(angle);

        normalX *= standardDeviation;
        normalZ *= standardDeviation;

        return new Vector3(normalX, 0.5f, normalZ);
    }

    private Vector3 GetValidTargetPosition(Vector3 spawnPosition)
    {
        for (int i = 0; i < 20; i++)
        {
            Vector3 targetPosition = GetRandomGaussianPosition();

            if (IsValidPath(spawnPosition, targetPosition))
            {
                return targetPosition;
            }
        }

        return new Vector3(0f, 0.5f, 0f);
    }

    private bool IsValidPath(Vector3 spawnPosition, Vector3 targetPosition)
    {
        Vector3 centerDirection = -spawnPosition;
        Vector3 moveDirection = targetPosition - spawnPosition;

        centerDirection.y = 0f;
        moveDirection.y = 0f;

        moveDirection.Normalize();

        float dot = Vector3.Dot(centerDirection, moveDirection);

        float distance = Vector3.Cross(
            centerDirection, moveDirection
        ).magnitude;

        return dot > 0f && distance < validPathRadius;
    }

    private void SpawnEnemy()
    {
        Vector3 spawnPosition = GetSpawnPosition();

        Vector3 targetPosition = GetValidTargetPosition(spawnPosition);

        Vector3 moveDirection = targetPosition - spawnPosition;

        EnemyMovements enemy = Instantiate(
            enemyMovements,
            spawnPosition,
            Quaternion.identity
        );

        enemies.Add( enemy );
        enemy.EnemyDestroyed += RemoveDestroyedEnemy;
        enemy.Initialize(moveDirection);
    }

    private void RemoveDestroyedEnemy(EnemyMovements enemy)
    {
        enemy.EnemyDestroyed -= RemoveDestroyedEnemy;
        enemies.Remove(enemy);
    }
    public void ClearAllEnemies()
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i] != null)
            {
                enemies[i].EnemyDestroyed -= RemoveDestroyedEnemy;
                Destroy(enemies[i].gameObject);
            }
        }

        enemies.Clear();
    }

    public void ReduceDifficulty()
    {
        spawnInterval += reviveIntervalBonus;
        spawnInterval = Mathf.Min(spawnInterval, maxSpawnInterval);
        spawnTimer = 0f;
    }
}