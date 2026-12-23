using UnityEngine;

public sealed class GameManager: MonoBehaviour
{
    public GameObject gameOverUI;
    public GameObject winUI;

    private void Start()
    {
        gameOverUI.SetActive(false);
        winUI.SetActive(false);
    }

    public void Win()
    {
        Time.timeScale = 0f;
        winUI.SetActive(true);
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        gameOverUI.SetActive(true);
    }
}