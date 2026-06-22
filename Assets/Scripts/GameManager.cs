using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("Таймер")]
    public float gameTime = 0f;
    private bool isGameActive = true;
    private bool levelCompleted = false;
    private bool isGameLost = false;

    private int playerPoints = 0;
    private bool showResultWindow = false;
    private string nextLevelName = "";

    private static List<PlayerRecord> records = new List<PlayerRecord>();
    private static string currentPlayerName = "";

    void Start()
    {
        gameTime = 0f;
        isGameActive = true;
        levelCompleted = false;
        isGameLost = false;
        showResultWindow = false;

        string currentLevel = SceneManager.GetActiveScene().name;
        Debug.Log("Загружен уровень: " + currentLevel);

        if (currentLevel == "Level0")
        {
            nextLevelName = "Level1";
        }
        else if (currentLevel == "Level1")
        {
            nextLevelName = "Level2";
        }
        else if (currentLevel == "Level2")
        {
            nextLevelName = "";
        }
        else
        {
            nextLevelName = "";
        }

        if (PlayerPrefs.HasKey("CurrentPlayerName"))
        {
            currentPlayerName = PlayerPrefs.GetString("CurrentPlayerName");
        }

        LoadRecords();

        GameObject[] blocks = GameObject.FindGameObjectsWithTag("Block");
        Debug.Log("Найдено блоков: " + blocks.Length);
    }

    void LoadRecords()
    {
        records.Clear();
        for (int i = 0; i < 10; i++)
        {
            if (PlayerPrefs.HasKey("Record_Name_" + i) && PlayerPrefs.HasKey("Record_Score_" + i))
            {
                PlayerRecord record = new PlayerRecord();
                record.playerName = PlayerPrefs.GetString("Record_Name_" + i);
                record.score = PlayerPrefs.GetInt("Record_Score_" + i);
                record.time = PlayerPrefs.GetFloat("Record_Time_" + i);
                record.level = PlayerPrefs.GetInt("Record_Level_" + i);
                records.Add(record);
            }
        }
        records.Sort((a, b) => b.score.CompareTo(a.score));
    }

    void SaveRecord()
    {
        string currentLevel = SceneManager.GetActiveScene().name;
        int levelNum = 0;
        if (currentLevel == "Level0") levelNum = 0;
        else if (currentLevel == "Level1") levelNum = 1;
        else if (currentLevel == "Level2") levelNum = 2;

        PlayerRecord newRecord = new PlayerRecord();
        newRecord.playerName = currentPlayerName;
        newRecord.score = playerPoints;
        newRecord.time = gameTime;
        newRecord.level = levelNum;

        records.Add(newRecord);
        records.Sort((a, b) => b.score.CompareTo(a.score));

        for (int i = 0; i < Mathf.Min(10, records.Count); i++)
        {
            PlayerPrefs.SetString("Record_Name_" + i, records[i].playerName);
            PlayerPrefs.SetInt("Record_Score_" + i, records[i].score);
            PlayerPrefs.SetFloat("Record_Time_" + i, records[i].time);
            PlayerPrefs.SetInt("Record_Level_" + i, records[i].level);
        }
        PlayerPrefs.Save();

        Debug.Log("Рекорд сохранен: имя=" + currentPlayerName + ", очки=" + playerPoints + ", время=" + gameTime + ", уровень=" + levelNum);
    }

    public static void SetCurrentPlayerName(string name)
    {
        currentPlayerName = name;
        PlayerPrefs.SetString("CurrentPlayerName", name);
        PlayerPrefs.Save();
    }

    public static string GetCurrentPlayerName()
    {
        return currentPlayerName;
    }

    void Update()
    {
        if (isGameActive && !levelCompleted && !isGameLost)
        {
            gameTime += Time.deltaTime;
        }

        if (!levelCompleted && !isGameLost && isGameActive)
        {
            GameObject[] blocks = GameObject.FindGameObjectsWithTag("Block");

            if (blocks.Length == 0)
            {
                Debug.Log("Все блоки уничтожены! ПОБЕДА!");
                WinGame();
            }
        }
    }

    void WinGame()
    {
        Debug.Log("Вызов WinGame");
        isGameActive = false;
        levelCompleted = true;
        showResultWindow = true;
        SaveRecord();
    }

    public void GameLose()
    {
        Debug.Log("Вызов GameLose");
        isGameActive = false;
        isGameLost = true;
        showResultWindow = true;
    }

    void OnGUI()
    {
        if (showResultWindow)
        {
            float screenWidth = Screen.width;
            float screenHeight = Screen.height;

            Rect windowRect = new Rect(screenWidth / 2 - 700, screenHeight / 2 - 500, 1400, 1000);
            GUI.Window(1, windowRect, ResultWindow, isGameLost ? "ПОРАЖЕНИЕ" : "ПОБЕДА");
        }
    }

    void ResultWindow(int windowID)
    {
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 80;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.yellow;

        GUIStyle textStyle = new GUIStyle(GUI.skin.label);
        textStyle.fontSize = 64;
        textStyle.fontStyle = FontStyle.Bold;

        GUIStyle bigTextStyle = new GUIStyle(GUI.skin.label);
        bigTextStyle.fontSize = 72;
        bigTextStyle.fontStyle = FontStyle.Bold;
        bigTextStyle.alignment = TextAnchor.MiddleCenter;

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 64;
        buttonStyle.fontStyle = FontStyle.Bold;

        GUILayout.BeginVertical();
        GUILayout.Space(80);

        if (!isGameLost)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Space(200);
            GUILayout.Label("ПОЗДРАВЛЯЕМ!", titleStyle, GUILayout.Width(1000));
            GUILayout.EndHorizontal();

            GUILayout.Space(50);

            GUILayout.BeginHorizontal();
            GUILayout.Space(200);
            GUILayout.Label("УРОВЕНЬ ПРОЙДЕН!", bigTextStyle, GUILayout.Width(1000));
            GUILayout.EndHorizontal();

            GUILayout.Space(80);

            GUILayout.BeginHorizontal();
            GUILayout.Space(200);
            GUILayout.Label("ВРЕМЯ ПРОХОЖДЕНИЯ:", textStyle, GUILayout.Width(600));
            GUILayout.Label(gameTime.ToString("F1") + " СЕК", textStyle, GUILayout.Width(400));
            GUILayout.EndHorizontal();

            GUILayout.Space(50);

            GUILayout.BeginHorizontal();
            GUILayout.Space(200);
            GUILayout.Label("НАБРАНО ОЧКОВ:", textStyle, GUILayout.Width(600));
            GUILayout.Label(playerPoints.ToString(), textStyle, GUILayout.Width(400));
            GUILayout.EndHorizontal();

            GUILayout.Space(80);
        }
        else
        {
            GUILayout.Space(120);

            GUILayout.BeginHorizontal();
            GUILayout.Space(200);
            GUILayout.Label("ВЫ ПРОИГРАЛИ!", titleStyle, GUILayout.Width(1000));
            GUILayout.EndHorizontal();

            GUILayout.Space(80);

            GUILayout.BeginHorizontal();
            GUILayout.Space(200);
            GUILayout.Label("ПОПРОБУЙТЕ ЕЩЕ РАЗ", textStyle, GUILayout.Width(1000));
            GUILayout.EndHorizontal();

            GUILayout.Space(120);
        }

        GUILayout.BeginHorizontal();
        GUILayout.Space(200);

        if (!isGameLost && !string.IsNullOrEmpty(nextLevelName))
        {
            if (GUILayout.Button("СЛЕДУЮЩИЙ УРОВЕНЬ", buttonStyle, GUILayout.Width(550), GUILayout.Height(130)))
            {
                SceneManager.LoadScene(nextLevelName);
            }
            GUILayout.Space(80);
        }

        if (GUILayout.Button("ГЛАВНОЕ МЕНЮ", buttonStyle, GUILayout.Width(550), GUILayout.Height(130)))
        {
            SceneManager.LoadScene("Menu");
        }

        GUILayout.Space(80);

        if (GUILayout.Button("ВЫХОД", buttonStyle, GUILayout.Width(500), GUILayout.Height(130)))
        {
            Application.Quit();
        }

        GUILayout.EndHorizontal();

        GUILayout.Space(80);
        GUILayout.EndVertical();
        GUI.DragWindow();
    }

    public float GetGameTime()
    {
        return gameTime;
    }

    public void AddPoints(int points)
    {
        playerPoints += points;
    }
}

public class PlayerRecord
{
    public string playerName;
    public int score;
    public float time;
    public int level;
}