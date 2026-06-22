using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerScript : MonoBehaviour
{
    [Header("Настройки движения")]
    public float playerVelocity = 8f;
    public float boundary = 5.46f;

    [Header("Звуковые эффекты")]
    public AudioClip pointSound;
    public AudioClip lifeSound;

    private Vector3 playerPosition;
    private int playerLives;
    private int playerPoints;
    private AudioSource audioSource;
    private bool gameOver = false;

    void Start()
    {
        playerPosition = transform.position;
        playerLives = 3;
        playerPoints = 0;
        audioSource = GetComponent<AudioSource>();

        ApplySavedMusicSettings();
    }

    void ApplySavedMusicSettings()
    {
        if (PlayerPrefs.HasKey("MusicOn"))
        {
            bool musicOn = PlayerPrefs.GetInt("MusicOn") == 1;
            AudioSource[] allAudioSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
            foreach (AudioSource source in allAudioSources)
            {
                source.mute = !musicOn;
            }
        }
    }

    void Update()
    {
        if (gameOver) return;

        float horizontal = Input.GetAxis("Horizontal");
        playerPosition.x += horizontal * playerVelocity * Time.deltaTime;
        playerPosition.x = Mathf.Clamp(playerPosition.x, -boundary, boundary);
        transform.position = playerPosition;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("Menu");
        }

        // Проверка на проигрыш (жизни закончились)
        if (playerLives <= 0)
        {
            gameOver = true;
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                gm.GameLose();
            }
            else
            {
                SceneManager.LoadScene("Menu");
            }
        }
    }

    void AddPoints(int points)
    {
        playerPoints += points;

        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            gm.AddPoints(points);
        }

        if (pointSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(pointSound);
        }
    }

    void TakeLife()
    {
        playerLives--;

        if (lifeSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(lifeSound);
        }
    }

    void OnGUI()
    {
        if (gameOver) return;

        GUIStyle style = new GUIStyle();
        style.fontSize = 28;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.yellow;

        GameManager gm = FindFirstObjectByType<GameManager>();
        float time = gm != null ? gm.GetGameTime() : 0;

        string text = "ЖИЗНИ: " + playerLives +
                      "   ОЧКИ: " + playerPoints +
                      "   ВРЕМЯ: " + time.ToString("F1");
        GUI.Label(new Rect(10, 8, 600, 40), text, style);
    }

    public int GetPoints()
    {
        return playerPoints;
    }
}