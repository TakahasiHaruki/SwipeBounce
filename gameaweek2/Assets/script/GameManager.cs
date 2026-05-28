using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;

    public TextMeshProUGUI scoreText;

    bool isCleared = false;

    void Awake()
    {
        // Singleton化
        if (instance == null)
        {
            instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        UpdateScore();
    }

    void Update()
    {
        // クリア済みなら処理しない
        if (isCleared) return;

        Enemy[] enemies = FindObjectsOfType<Enemy>();

        if (enemies.Length == 0)
        {
            isCleared = true;

            // 1.5秒後にクリア画面
            Invoke("ClearGame", 1.5f);
        }
    }

    public void AddScore(int value)
    {
        score += value;

        UpdateScore();
    }

    void UpdateScore()
    {
        if (scoreText != null)
        {
            scoreText.text = "SCORE : " + score;
        }
    }

    void ClearGame()
    {
        SceneManager.LoadScene("ClearScene");
    }

    // スコア表示UIを更新し直す用
    public void SetScoreText(TextMeshProUGUI text)
    {
        scoreText = text;

        UpdateScore();
    }
}