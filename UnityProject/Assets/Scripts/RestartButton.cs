using UnityEngine;

public class RestartButton : MonoBehaviour
{
    public void OnRestartClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartNewGame();
        }
    }
}