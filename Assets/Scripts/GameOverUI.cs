using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject gameOverPanel;

    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text finalTimeText;

    private void Awake()
    {
        gameOverPanel.SetActive(false);
    }

    private void OnEnable()
    {
        gameManager.OnGameOver += ShowGameOver;
    }

    private void OnDisable()
    {
        gameManager.OnGameOver -= ShowGameOver;
    }

    private void ShowGameOver()
    {
        finalScoreText.text = gameManager.Score.ToString();

        int totalSeconds = Mathf.FloorToInt(
            gameManager.SurvivalTime);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        finalTimeText.text = $"{minutes:00}:{seconds:00}";

        gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}