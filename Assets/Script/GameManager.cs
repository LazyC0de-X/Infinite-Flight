//LazyCodeX


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool gameOver;
    public bool playmode;
    public bool started;
    public bool isGameStarted;

    private void Awake()
    {
        // Singleton pattern (safe version)
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // START GAME
    public void StartGame()
    {
        playmode = true;
        gameOver = false;
        isGameStarted = true;

        // Example hook
        // ScoreManager.Instance.StartScore();
    }

    // GAME OVER
    public void GameOver()
    {
        if (gameOver) return;

        playmode = false;
        gameOver = true;

        Debug.Log("Game Over");

        // Example hooks
        // ScoreManager.Instance.StopScore();
        // UIManager.Instance.ShowGameOver();
    }

    // RESTART GAME
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}