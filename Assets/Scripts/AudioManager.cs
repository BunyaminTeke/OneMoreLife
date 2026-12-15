using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerLife playerLife;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private CollectibleSpawner collectibleSpawner;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip collectClip;
    [SerializeField] private AudioClip extraLifeClip;
    [SerializeField] private AudioClip deathClip;
    [SerializeField] private AudioClip reviveClip;
    [SerializeField] private AudioClip gameOverClip;
    [SerializeField] private AudioClip buttonClickClip;

    private void OnEnable()
    {
        collectibleSpawner.OnCollectibleCollected += PlayCollectSound;

        playerLife.OnExtraLifeGained += PlayExtraLifeSound;
        playerLife.OnDeath += PlayDeathSound;

        gameManager.OnReviveCompleted += PlayReviveSound;
        gameManager.OnGameOver += PlayGameOverSound;
    }

    private void OnDisable()
    {
        collectibleSpawner.OnCollectibleCollected -= PlayCollectSound;

        playerLife.OnExtraLifeGained -= PlayExtraLifeSound;
        playerLife.OnDeath -= PlayDeathSound;

        gameManager.OnReviveCompleted -= PlayReviveSound;
        gameManager.OnGameOver -= PlayGameOverSound;
    }

    private void PlayCollectSound()
    {
        PlaySound(collectClip);
    }

    private void PlayExtraLifeSound()
    {
        PlaySound(extraLifeClip);
    }

    private void PlayDeathSound(bool canRevive)
    {
        if (canRevive)
            PlaySound(deathClip);
    }

    private void PlayReviveSound()
    {
        PlaySound(reviveClip);
    }

    private void PlayGameOverSound()
    {
        musicSource.Stop();

        PlaySound(gameOverClip);
    }

    public void PlayButtonClickSound()
    {
        PlaySound(buttonClickClip);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}