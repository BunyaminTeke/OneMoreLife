using System;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private float lifeDuration = 15f;
    private float lifeTimer = 0f;

    public event Action<Collectible> OnCollected;
    public event Action<Collectible> OnDestroyed;
    public float LifetimeRatio =>
        Mathf.Clamp01(1f - (lifeTimer / lifeDuration));

    private bool isCollected = false;
    private void Update()
    {
        HandleLifeTime();
    }

    private void HandleLifeTime()
    {
        lifeTimer += Time.deltaTime;

        if (lifeTimer >= lifeDuration)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }
    private void Collect()
    {

        if (isCollected)
            return;

        isCollected = true;

        OnCollected?.Invoke(this);
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        OnDestroyed?.Invoke(this);
    }
}