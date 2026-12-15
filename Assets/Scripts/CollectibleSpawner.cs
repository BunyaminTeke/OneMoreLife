using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
using System;

public class CollectibleSpawner : MonoBehaviour
{

    [SerializeField] private Collectible collectiblePrefab;
    [SerializeField] private Transform player;
    [SerializeField] private GameManager gameManager;

    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private float spawnLimit = 9f;
    [SerializeField] private float minPlayerDistance = 3f;

    private List<Collectible> collectibles = new List<Collectible>();

    private float spawnTimer = 0f;
    public event Action OnCollectibleCollected;

    void Update()
    {
        if (!gameManager.IsGameRunning)
            return;

        HandleSpawning();
    }

    private void HandleSpawning()
    {
        spawnTimer += Time.deltaTime;


        if(spawnTimer >= spawnInterval)
        {

            SpawnCollectible();
            spawnTimer -= spawnInterval;
        }
    }

    private Vector3 GetRandomPosition()
    {
        float positionX = Random.Range(-spawnLimit, spawnLimit);
        float positionZ = Random.Range(-spawnLimit, spawnLimit);

        return new Vector3(positionX, 0.5f, positionZ);
    }

    private bool IsValidPosition(Vector3 position)
    {
        Vector3 offset = player.position - position;
        offset.y = 0f;

        return offset.sqrMagnitude >=
               minPlayerDistance * minPlayerDistance;
    }

    private void SpawnCollectible()
    {
        for (int i = 0; i < 20; i++)
        {
            Vector3 position = GetRandomPosition();

            if (IsValidPosition(position))
            {
                Collectible collectible = Instantiate(collectiblePrefab, position,
                            Quaternion.identity);

                collectibles.Add(collectible);

                collectible.OnDestroyed += RemoveDestroyedCollectible;
                collectible.OnCollected += HandleCollected;

                return;
            }
        }
    }

    private void HandleCollected(Collectible collectible)
    {
        OnCollectibleCollected?.Invoke();
    }

    private void RemoveDestroyedCollectible(Collectible collectible)
    {
        collectible.OnCollected -= HandleCollected;
        collectible.OnDestroyed -= RemoveDestroyedCollectible;

        collectibles.Remove(collectible);
    }

    public void ClearAllCollectibles()
    {

        for (int i = 0; i < collectibles.Count; i++)
        {
            if (collectibles[i] != null)
            {
                collectibles[i].OnCollected -= HandleCollected;
                collectibles[i].OnDestroyed -= RemoveDestroyedCollectible;

                Destroy(collectibles[i].gameObject);
            }
        }

        collectibles.Clear();
        spawnTimer = 0f;
    }
}
