using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PlayerLife playerLife;

    [Header("Score and Time")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;

    [Header("Extra Lives")]
    [SerializeField] private Image[] hearts;
    [SerializeField] private Color activeHeartColor = Color.red;
    [SerializeField] private Color inactiveHeartColor = Color.gray;

    [Header("Energy")]
    [SerializeField] private RectTransform energyFill;
    [SerializeField] private TMP_Text energyText;

    private void LateUpdate()
    {
        UpdateScore();
        UpdateTime();
        UpdateExtraLives();
        UpdateEnergy();
    }

    private void UpdateScore()
    {
        scoreText.text = gameManager.Score.ToString();
    }

    private void UpdateTime()
    {
        int totalSeconds = Mathf.FloorToInt(gameManager.SurvivalTime);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timeText.text = $"{minutes:00}:{seconds:00}";
    }

    private void UpdateExtraLives()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < playerLife.ExtraLife)
            {
                hearts[i].color = activeHeartColor;
            }
            else
            {
                hearts[i].color = inactiveHeartColor;
            }
        }
    }

    private void UpdateEnergy()
    {
        float ratio = Mathf.Clamp01(playerLife.EnergyRatio);

        energyFill.localScale = new Vector3(ratio, 1f, 1f);

        int percentage = Mathf.RoundToInt(ratio * 100f);

        energyText.text = $"{percentage}%";
    }
}