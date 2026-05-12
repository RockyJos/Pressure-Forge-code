using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public TimerScript timer;
    public GameObject endScreenPanel;
    public TMP_Text endDiamondText;
    public Button restartButton;
    public MusicManager musicManager;

    private bool gameEnded = false;

    void Start()
    {
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartGame);
        }

        if (endScreenPanel != null)
        {
            endScreenPanel.SetActive(false);
        }

        if (musicManager == null)
        {
            musicManager = FindObjectOfType<MusicManager>();
        }
    }

    void Update()
    {
        if (!gameEnded && timer != null)
        {
            if (timer.timeLeft <= 0)
            {
                EndGame();
            }

            if (timer.diamonds >= 10)
            {
                EndGame();
            }
        }
    }

    void EndGame()
    {
        gameEnded = true;

        if (endScreenPanel != null)
        {
            endScreenPanel.SetActive(true);

            if (endDiamondText != null && timer != null)
            {
                endDiamondText.text = "Diamonds made: " + timer.diamonds.ToString();
            }
        }

        // Stop spawning coal
        CoalSpawn spawner = FindObjectOfType<CoalSpawn>();
        if (spawner != null)
        {
            spawner.enabled = false;
        }

        // Stop background music
        if (musicManager != null)
        {
            musicManager.StopMusic();
        }
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}