using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ClearManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    void Start()
    {
        scoreText.text ="SCORE : " + GameManager.instance.score;
    }

    public void Retry()
    {
        GameManager.instance.score = 0;

        SceneManager.LoadScene("GameScene");
    }
    public void BackTitle()
    {
        GameManager.instance.score = 0;

        SceneManager.LoadScene("TitleScene");
    }
}