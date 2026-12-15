using UnityEngine;
using System.Collections;
using System;

public class GameManager : MonoBehaviour
{

    private bool isGameRunning = true;
    [SerializeField] private float survivalTime = 0f;
    [SerializeField] private float reviveDuration = 2f;
    public bool IsGameRunning => isGameRunning;
    public float SurvivalTime => survivalTime;
    [SerializeField] private PlayerLife playerLife;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private CollectibleSpawner collectibleSpawner;

    [SerializeField] private float scorePerSecond = 10f;
    [SerializeField] private int collectibleScore = 50;

    private float score = 0f;
    public event Action OnGameOver;
    public int Score => Mathf.FloorToInt(score);
    public event Action<int> OnReviveCountdown;
    public event Action OnReviveCompleted;


    void Update()
    {
        if (!isGameRunning)
            return;

        HandleTimer();
        HandleScore();
    }


    void HandleScore()
    {
        score += scorePerSecond * Time.deltaTime;
    }
    void HandleTimer()
    {  
        survivalTime += Time.deltaTime;   
    }
    private void OnEnable()
    {
        if (playerLife != null)
            playerLife.OnDeath += HandlePlayerDeath;

        if (collectibleSpawner != null)
            collectibleSpawner.OnCollectibleCollected += HandleCollectibleCollected;
    }

    private void OnDisable()
    {
        if (playerLife != null)
            playerLife.OnDeath -= HandlePlayerDeath;

        if (collectibleSpawner != null)
            collectibleSpawner.OnCollectibleCollected -= HandleCollectibleCollected;
    }

    private void HandleCollectibleCollected()
    {
        if (!isGameRunning)
            return;

        score += collectibleScore;
    }
    private void HandlePlayerDeath(bool canRevive)
    {
        isGameRunning = false;

        if (canRevive)
        {
            StartCoroutine(ReviveRoutine());
        }
        else
        {
            enemySpawner.ClearAllEnemies();
            collectibleSpawner.ClearAllCollectibles();

            OnGameOver?.Invoke();
        }
    }

    private IEnumerator ReviveRoutine()
    {
        enemySpawner.ClearAllEnemies();
        collectibleSpawner.ClearAllCollectibles();

        enemySpawner.ReduceDifficulty();

        yield return null;

        playerLife.Revive();

        float remainingTime = reviveDuration;

        while (remainingTime > 0f)
        {
            OnReviveCountdown?.Invoke(
                Mathf.CeilToInt(remainingTime));

            yield return null;

            remainingTime -= Time.deltaTime;
        }

        isGameRunning = true;

        OnReviveCompleted?.Invoke();
    }
}
