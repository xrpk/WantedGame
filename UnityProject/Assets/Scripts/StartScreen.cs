using UnityEngine;
using UnityEngine.UI;

public class StartScreen : MonoBehaviour
{
    [Header("UI References")]
    public GameObject startScreenPanel;
    public Button startButton;

    void Start()
    {
        // Show start screen on game start
        if (startScreenPanel != null)
        {
            startScreenPanel.SetActive(true);
        }

        // Pause the game
        Time.timeScale = 0f;

        // Setup button listener
        if (startButton != null)
        {
            startButton.onClick.AddListener(OnStartButtonClicked);
        }
    }

    public void OnStartButtonClicked()
    {
        // Hide start screen
        if (startScreenPanel != null)
        {
            startScreenPanel.SetActive(false);
        }

        // Resume game
        Time.timeScale = 1f;

        // Tell GameManager to start the game
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartNewGame();
        }
    }
}