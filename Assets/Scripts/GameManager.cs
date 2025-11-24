using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Panels")]
    [SerializeField] private GameObject startScreen;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        Time.timeScale = 0f;

        if (startScreen != null) startScreen.SetActive(true);
        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (playerMovement != null)
            playerMovement.enabled = false;
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        if (startScreen != null) startScreen.SetActive(false);

        if (playerMovement != null)
            playerMovement.enabled = true;

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.StartTimer();
    }

    public void ShowWin()
    {
        Time.timeScale = 0f;
        if (winPanel != null) winPanel.SetActive(true);

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.StopTimer();
            ScoreManager.Instance.SaveHighScore();
        }
    }

    public void ShowGameOver()
    {
        Time.timeScale = 0f;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.StopTimer();
            ScoreManager.Instance.SaveHighScore();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
