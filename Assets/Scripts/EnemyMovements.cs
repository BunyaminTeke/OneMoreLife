using System;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;

public class EnemyMovements : MonoBehaviour
{
    [Header("Enemy Movements Settings")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotationSpeed = 360f;
    [SerializeField] private float destroyDistance = 20f;
    public float DestroyDistance => destroyDistance;
    private Vector3 moveDirection;

    public event Action<EnemyMovements> EnemyDestroyed;

    void Update()
    {
        HandleMove();
        CheckDestroyDistance();
    }

    private void OnDestroy()
    {
        EnemyDestroyed?.Invoke(this);
    }

    private void CheckDestroyDistance()
    {
        Vector3 offset = transform.position;
        offset.y = 0f;

        if (offset.sqrMagnitude > destroyDistance * destroyDistance)
        {
            Destroy(this.gameObject);
        }
    }

    void HandleMove()
    {
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }

    public void Initialize(Vector3 direction)
    {
        direction.y = 0f;

        if (direction == Vector3.zero)
        {
            direction = new Vector3(1f, 0f, 1f);
            Debug.LogWarning("Geçersiz düşman yönü! Varsayılan yön kullanıldı.");
        }

        moveDirection = direction.normalized;
    }
}