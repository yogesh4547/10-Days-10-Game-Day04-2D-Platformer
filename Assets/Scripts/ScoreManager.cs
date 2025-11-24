using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI highScoreText;

    private int score = 0;
    private float startTime;
    private float elapsedTime;
    private bool timerRunning = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateScoreUI();
        UpdateTimerUI();
        LoadHighScore();
    }

    void Update()
    {
        if (timerRunning)
        {
            elapsedTime = Time.time - startTime;
            UpdateTimerUI();
        }
    }

    public void StartTimer()
    {
        timerRunning = true;
        startTime = Time.time;
    }

    public void StopTimer()
    {
        timerRunning = false;
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    public float GetTime()
    {
        return elapsedTime;
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);
            timerText.text = string.Format("Time: {0:00}:{1:00}", minutes, seconds);
        }
    }

    void LoadHighScore()
    {
        if (highScoreText != null)
        {
            int bestScore = PlayerPrefs.GetInt("HighScore", 0);
            highScoreText.text = "Best: " + bestScore;
        }
    }

    public void SaveHighScore()
    {
        int currentBest = PlayerPrefs.GetInt("HighScore", 0);
        if (score > currentBest)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
            LoadHighScore();
        }
    }
}
