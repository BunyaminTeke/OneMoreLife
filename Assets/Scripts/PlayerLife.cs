using System;
using UnityEngine;

public class PlayerLife : MonoBehaviour
{
    [Header("Player Life Settings")]
    [SerializeField] int extraLife;
    private bool isDead;
    public bool IsDead => isDead;
    public event Action<bool> OnDeath;


    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float energyPerCollectible = 20f;
    [SerializeField] private int maxExtraLife = 3;
    [SerializeField] private CollectibleSpawner collectibleSpawner;
    private float energy = 0f;

    public float EnergyRatio => energy / maxEnergy;
    public int ExtraLife => extraLife;
    public event Action OnExtraLifeGained;


    private void Die()
    {
        isDead = true;

        bool canRevive = extraLife > 0;

        if (canRevive)
        {
            extraLife--;
        }

        OnDeath?.Invoke(canRevive);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy") && isDead == false)
        {
            Die();
        }
    }

    public void Revive()
    {
        isDead = false;
    }

    private void OnEnable()
    {
        if(collectibleSpawner != null) 
            collectibleSpawner.OnCollectibleCollected += IncreaseEnergy;
    }
    private void OnDisable()
    {
        if(collectibleSpawner != null) 
        collectibleSpawner.OnCollectibleCollected -= IncreaseEnergy;
    }

    private void IncreaseEnergy()
    {
        if (isDead || extraLife >= maxExtraLife)
            return;

        energy += energyPerCollectible;

        if (energy >= maxEnergy)
        {
            extraLife++;
            energy = 0f;

            OnExtraLifeGained?.Invoke();
        }
    }
}
