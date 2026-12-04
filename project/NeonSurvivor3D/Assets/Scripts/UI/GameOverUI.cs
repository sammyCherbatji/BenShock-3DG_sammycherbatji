using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text finalScoreText;

    private void Start()
    {
        Time.timeScale = 1f;

        if (finalScoreText != null)
        {
            finalScoreText.text =
                "FINAL SCORE: " + ScoreManager.finalScore;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        string lastLevel = PlayerPrefs.GetString(
            "LastPlayedLevel",
            "Level1"
        );

        SceneManager.LoadScene(lastLevel);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}