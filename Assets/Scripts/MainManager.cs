using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainManager : MonoBehaviour
{
    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;

    public Text ScoreText;
    public Text HighScoreText; // Add a UI Text to display high score
    public GameObject GameOverText;

    private bool m_Started = false;
    private int m_Points;
    private bool m_GameOver = false;

    private string highScoreFile;
    private HighScoreData highScoreData;

    public Button BackToMenuButton;

    void Start()
    {
        highScoreFile = Application.persistentDataPath + "/highscore.json";
        LoadHighScore();

        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);

        int[] pointCountArray = new[] { 1, 1, 2, 2, 5, 5 };
        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                var brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
    }

    private void Update()
    {
        if (!m_Started)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                m_Started = true;
                float randomDirection = Random.Range(-1.0f, 1.0f);
                Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                forceDir.Normalize();

                Ball.transform.SetParent(null);
                Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
            }
        }
        else if (m_GameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    void AddPoint(int point)
    {
        m_Points += point;
        ScoreText.text = $"Score : {m_Points}";
    }

    public void GameOver()
    {
        m_GameOver = true;
        GameOverText.SetActive(true);

        // Check if new high score
        if (m_Points > highScoreData.highScore)
        {
            highScoreData.highScore = m_Points;
            highScoreData.playerName = GameManager.Instance.userName;
            SaveHighScore();
        }

        UpdateHighScoreUI();
    }

    void LoadHighScore()
    {
        if (File.Exists(highScoreFile))
        {
            string json = File.ReadAllText(highScoreFile);

            if (!string.IsNullOrEmpty(json))
            {
                highScoreData = JsonUtility.FromJson<HighScoreData>(json);
            }
            else
            {
                highScoreData = new HighScoreData { playerName = "None", highScore = 0 };
            }
        }
        else
        {
            highScoreData = new HighScoreData { playerName = "None", highScore = 0 };
        }

        UpdateHighScoreUI();
    }


    void SaveHighScore()
    {
        string json = JsonUtility.ToJson(highScoreData);
        File.WriteAllText(highScoreFile, json);
    }

    void UpdateHighScoreUI()
    {
        HighScoreText.text = $"High Score: {highScoreData.playerName} : {highScoreData.highScore}";
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0);
        Destroy(GameManager.Instance.gameObject);
    }
}
