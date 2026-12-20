using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverScreen;
    public GameObject victoryScreen;
    public TextMeshProUGUI scoreText;

    private int score = 0;

    void Start()
    {
        UpdateScore(0);
    }

    public void AddScore(int pointsToAdd)
    {
        score += pointsToAdd;
        UpdateScore(score);
    }

    private void UpdateScore(int currentScore)
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore;
        }
    }

    public void ShowGameOver()
    {
        gameOverScreen.SetActive(true);
    }

    public void ShowVictory()
    {
        victoryScreen.SetActive(true);

        AudioSource cameraAudio = Camera.main.GetComponent<AudioSource>();
        if (cameraAudio != null)
        {
            cameraAudio.Stop();
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}