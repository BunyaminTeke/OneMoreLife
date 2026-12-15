using UnityEngine;

public class PlayerLife : MonoBehaviour
{
    [Header("Player Life Settings")]
    [SerializeField] int extraLife;
    private bool isDead;
    public bool IsDead => isDead;

    private void Die()
    {
        isDead = true;
        Debug.Log("Oyuncu öldü!");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy") && isDead == false)
        {
            Die();
        }
    }
}
