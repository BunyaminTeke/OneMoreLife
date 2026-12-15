using UnityEngine;
using TMPro;

public class ReviveUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject revivePanel;
    [SerializeField] private TMP_Text countdownText;

    private void Awake()
    {
        revivePanel.SetActive(false);
    }

    private void OnEnable()
    {
        gameManager.OnReviveCountdown += UpdateCountdown;
        gameManager.OnReviveCompleted += HideRevivePanel;
    }

    private void OnDisable()
    {
        gameManager.OnReviveCountdown -= UpdateCountdown;
        gameManager.OnReviveCompleted -= HideRevivePanel;
    }

    private void UpdateCountdown(int remainingSeconds)
    {
        revivePanel.SetActive(true);

        countdownText.text = remainingSeconds.ToString();
    }

    private void HideRevivePanel()
    {
        revivePanel.SetActive(false);
    }
}