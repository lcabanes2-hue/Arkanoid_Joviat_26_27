using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public BrickManager brickManager;
    public Player player;
    public GameObject ball;
    public GameObject ballPrefab;
    public GameObject powerUpPrefab;

    [Header("UI")]
    public GameObject menuPanel;
    public GameObject winPanel;
    public GameObject gameOverPanel;
    public GameObject messageLabel;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI bestText;
    public TextMeshProUGUI gameOverText;

    [Header("Partida")]
    public int startLives = 3;
    public float powerUpChance = 0.25f;
    public int extraBalls = 2;
    public float bigPaddleTime = 10f;
    public float piercingTime = 8f;

    [Header("Sons")]
    public AudioClip paddleSound;
    public AudioClip wallSound;
    public AudioClip brickHitSound;
    public AudioClip brickBreakSound;
    public AudioClip powerUpSound;
    public AudioClip lifeLostSound;
    public AudioClip gameOverSound;
    public AudioClip levelSound;
    public AudioClip launchSound;

    [HideInInspector] public bool piercing = false;

    private int score = 0;
    private int lives = 0;
    private int level = 1;
    private int bestScore = 0;
    private int bricksLeft = 0;
    private bool playing = false;
    private bool waitingLaunch = false;
    private float piercingTimer = 0;
    private Vector3 ballStart;
    private List<Ball> balls = new List<Ball>();
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        bestText.SetText("Best: " + bestScore);

        ballStart = ball.transform.position;
        balls.Add(ball.GetComponent<Ball>());
        ball.SetActive(false);

        menuPanel.SetActive(true);
        winPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        messageLabel.SetActive(false);

        lives = startLives;
        UpdateHud();
    }

    void Update()
    {
        if (playing && waitingLaunch && Input.GetKeyDown(KeyCode.Space))
        {
            waitingLaunch = false;
            messageLabel.SetActive(false);
            balls[0].Launch();
            PlaySound(launchSound, 0.5f);
        }

        if (piercing)
        {
            piercingTimer -= Time.deltaTime;
            if (piercingTimer <= 0)
            {
                SetPiercing(false);
            }
        }
    }

    public void StartGame()
    {
        score = 0;
        lives = startLives;
        level = 1;
        menuPanel.SetActive(false);
        StartLevel();
    }

    void StartLevel()
    {
        playing = true;
        bricksLeft = brickManager.CreateBricks(level);
        UpdateHud();
        ResetBalls();
    }

    void ResetBalls()
    {
        RemoveExtraBalls();
        Ball b = balls[0];
        b.gameObject.SetActive(true);
        b.Stop();
        b.transform.position = ballStart;
        waitingLaunch = true;
        messageLabel.SetActive(true);
    }

    void RemoveExtraBalls()
    {
        for (int i = balls.Count - 1; i >= 1; i--)
        {
            Destroy(balls[i].gameObject);
            balls.RemoveAt(i);
        }
    }

    public void AddScore(int points)
    {
        score += points;
        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save();
        }
        UpdateHud();
    }

    public void BrickDestroyed(Vector3 position, int resistance)
    {
        if (!playing) return;

        AddScore(10 * resistance * level);
        bricksLeft--;

        if (Random.value < powerUpChance)
        {
            SpawnPowerUp(position);
        }

        if (bricksLeft <= 0)
        {
            LevelComplete();
        }
    }

    public void BallLost(Ball b)
    {
        if (!playing) return;

        if (balls.Count > 1)
        {
            balls.Remove(b);
            Destroy(b.gameObject);
            return;
        }

        lives--;
        UpdateHud();

        if (lives <= 0)
        {
            GameOver();
        }
        else
        {
            PlaySound(lifeLostSound, 0.7f);
            ResetBalls();
        }
    }

    void LevelComplete()
    {
        playing = false;
        PlaySound(levelSound, 0.8f);
        StopEverything();
        winPanel.SetActive(true);
    }

    public void NextLevel()
    {
        winPanel.SetActive(false);
        level++;
        StartLevel();
    }

    void GameOver()
    {
        playing = false;
        PlaySound(gameOverSound, 0.8f);
        StopEverything();
        gameOverText.SetText("GAME OVER\nScore: " + score);
        gameOverPanel.SetActive(true);
    }

    void StopEverything()
    {
        waitingLaunch = false;
        messageLabel.SetActive(false);
        RemoveExtraBalls();
        balls[0].Stop();
        balls[0].gameObject.SetActive(false);
        SetPiercing(false);
        player.ResetSize();

        PowerUp[] fallingPowerUps = FindObjectsByType<PowerUp>(FindObjectsSortMode.None);
        foreach (PowerUp p in fallingPowerUps)
        {
            Destroy(p.gameObject);
        }
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void SpawnPowerUp(Vector3 position)
    {
        GameObject o = Instantiate(powerUpPrefab, position, Quaternion.identity);
        PowerUpType type = (PowerUpType)Random.Range(0, 4);
        o.GetComponent<PowerUp>().SetType(type);
    }

    public void CollectPowerUp(PowerUpType type)
    {
        if (!playing) return;

        PlaySound(powerUpSound, 0.7f);

        if (type == PowerUpType.MultiBall)
        {
            AddBalls();
        }
        else if (type == PowerUpType.ExtraLife)
        {
            lives++;
            UpdateHud();
        }
        else if (type == PowerUpType.BigPaddle)
        {
            player.Expand(bigPaddleTime);
        }
        else if (type == PowerUpType.Piercing)
        {
            SetPiercing(true);
            piercingTimer = piercingTime;
        }
    }

    void AddBalls()
    {
        Ball source = balls[0];
        Vector2 direction = source.GetDirection();
        if (direction == Vector2.zero)
        {
            direction = Vector2.up;
        }

        for (int i = 0; i < extraBalls; i++)
        {
            float angle = (i % 2 == 0) ? 25f : -25f;
            Vector2 newDirection = Quaternion.Euler(0, 0, angle) * direction;

            GameObject o = Instantiate(ballPrefab, source.transform.position, Quaternion.identity);
            Ball newBall = o.GetComponent<Ball>();

            foreach (Ball other in balls)
            {
                Physics2D.IgnoreCollision(o.GetComponent<Collider2D>(), other.GetComponent<Collider2D>());
            }

            balls.Add(newBall);
            newBall.SetPiercing(piercing);
            newBall.Launch(newDirection);
        }
    }

    void SetPiercing(bool active)
    {
        piercing = active;

        Brick[] bricks = brickManager.GetComponentsInChildren<Brick>();
        foreach (Brick b in bricks)
        {
            b.SetPiercing(active);
        }

        foreach (Ball b in balls)
        {
            b.SetPiercing(active);
        }
    }

    void UpdateHud()
    {
        scoreText.SetText("Score: " + score);
        livesText.SetText("Lives: " + lives);
        levelText.SetText("Level: " + level);
    }

    public void PlaySound(AudioClip clip, float volume)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }
}
