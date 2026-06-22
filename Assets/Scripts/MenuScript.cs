using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class MenuScript : MonoBehaviour
{
    public GUISkin menuSkin;
    private bool isMusicOn = true;
    private bool showSettings = false;
    private string tempPlayerName = "";
    private bool showNameInput = false;
    private bool showRecords = false;
    private List<PlayerRecord> records = new List<PlayerRecord>();

    void Start()
    {
        LoadMusicSettings();
        ApplyMusicToAllSources();
        LoadRecords();

        if (PlayerPrefs.HasKey("LastPlayerName"))
        {
            tempPlayerName = PlayerPrefs.GetString("LastPlayerName");
        }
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

    void LoadMusicSettings()
    {
        if (PlayerPrefs.HasKey("MusicOn"))
        {
            isMusicOn = PlayerPrefs.GetInt("MusicOn") == 1;
        }
        else
        {
            isMusicOn = true;
            PlayerPrefs.SetInt("MusicOn", 1);
            PlayerPrefs.Save();
        }
    }

    void ApplyMusicToAllSources()
    {
        AudioSource[] allAudioSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource source in allAudioSources)
        {
            source.mute = !isMusicOn;
        }
    }

    void SaveAndApplyMusicSettings()
    {
        PlayerPrefs.SetInt("MusicOn", isMusicOn ? 1 : 0);
        PlayerPrefs.Save();
        ApplyMusicToAllSources();
    }

    void OnGUI()
    {
        GUIStyle titleStyle = new GUIStyle();
        titleStyle.fontSize = 96;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.normal.textColor = Color.yellow;
        titleStyle.alignment = TextAnchor.MiddleCenter;

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 64;
        buttonStyle.fontStyle = FontStyle.Bold;
        buttonStyle.alignment = TextAnchor.MiddleCenter;

        GUIStyle textFieldStyle = new GUIStyle(GUI.skin.textField);
        textFieldStyle.fontSize = 56;

        GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.fontSize = 56;
        labelStyle.fontStyle = FontStyle.Bold;

        float screenWidth = Screen.width;
        float screenHeight = Screen.height;

        GUI.Label(new Rect(screenWidth / 2 - 500, screenHeight / 2 - 400, 1000, 180),
            "АРКАНОИД FROM DIMASYYYA", titleStyle);

        if (showNameInput)
        {
            Rect nameWindowRect = new Rect(screenWidth / 2 - 500, screenHeight / 2 - 300, 1000, 500);
            GUI.Window(3, nameWindowRect, NameInputWindow, "ВВОД ИМЕНИ");
        }
        else
        {
            // Кнопки увеличены в 2 раза
            if (GUI.Button(new Rect(screenWidth / 2 - 350, screenHeight / 2 - 100, 700, 140),
                "НАЧАТЬ ИГРУ", buttonStyle))
            {
                showNameInput = true;
            }

            if (GUI.Button(new Rect(screenWidth / 2 - 350, screenHeight / 2 + 70, 700, 140),
                "ТАБЛИЦА РЕКОРДОВ", buttonStyle))
            {
                LoadRecords();
                showRecords = true;
            }

            if (GUI.Button(new Rect(screenWidth / 2 - 350, screenHeight / 2 + 240, 700, 140),
                "НАСТРОЙКИ", buttonStyle))
            {
                showSettings = true;
            }

            if (GUI.Button(new Rect(screenWidth / 2 - 350, screenHeight / 2 + 410, 700, 140),
                "ВЫХОД", buttonStyle))
            {
                ExitGame();
            }
        }

        if (showSettings)
        {
            Rect windowRect = new Rect(screenWidth / 2 - 500, screenHeight / 2 - 350, 1000, 600);
            GUI.Window(0, windowRect, SettingsWindow, "НАСТРОЙКИ");
        }

        if (showRecords)
        {
            Rect windowRect = new Rect(screenWidth / 2 - 700, screenHeight / 2 - 500, 1400, 1000);
            GUI.Window(2, windowRect, RecordsWindow, "ТАБЛИЦА РЕКОРДОВ");
        }
    }

    void NameInputWindow(int windowID)
    {
        GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.fontSize = 52;
        labelStyle.fontStyle = FontStyle.Bold;

        GUIStyle textFieldStyle = new GUIStyle(GUI.skin.textField);
        textFieldStyle.fontSize = 52;

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 52;
        buttonStyle.fontStyle = FontStyle.Bold;

        GUILayout.BeginVertical();
        GUILayout.Space(80);

        GUILayout.Label("ВВЕДИТЕ ВАШЕ ИМЯ:", labelStyle);
        GUILayout.Space(40);

        tempPlayerName = GUILayout.TextField(tempPlayerName, textFieldStyle, GUILayout.Height(100));

        GUILayout.Space(60);

        GUILayout.BeginHorizontal();
        GUILayout.Space(200);

        if (GUILayout.Button("ИГРАТЬ", buttonStyle, GUILayout.Width(250), GUILayout.Height(100)))
        {
            if (tempPlayerName.Length > 0)
            {
                GameManager.SetCurrentPlayerName(tempPlayerName);
                PlayerPrefs.SetString("LastPlayerName", tempPlayerName);
                PlayerPrefs.Save();
                showNameInput = false;
                SaveAndApplyMusicSettings();
                SceneManager.LoadScene("Level0");
            }
        }

        GUILayout.Space(100);

        if (GUILayout.Button("ОТМЕНА", buttonStyle, GUILayout.Width(250), GUILayout.Height(100)))
        {
            showNameInput = false;
        }

        GUILayout.EndHorizontal();

        GUILayout.Space(60);
        GUILayout.EndVertical();
        GUI.DragWindow();
    }

    void SettingsWindow(int windowID)
    {
        GUIStyle labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.fontSize = 52;
        labelStyle.fontStyle = FontStyle.Bold;

        GUIStyle toggleStyle = new GUIStyle(GUI.skin.toggle);
        toggleStyle.fontSize = 52;

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 52;
        buttonStyle.fontStyle = FontStyle.Bold;

        GUILayout.BeginVertical();
        GUILayout.Space(100);

        GUILayout.BeginHorizontal();
        GUILayout.Label("МУЗЫКА:", labelStyle, GUILayout.Width(350));

        bool newMusicState = GUILayout.Toggle(isMusicOn, isMusicOn ? "ВКЛЮЧЕНА" : "ВЫКЛЮЧЕНА", toggleStyle, GUILayout.Width(450));

        if (newMusicState != isMusicOn)
        {
            isMusicOn = newMusicState;
            SaveAndApplyMusicSettings();
        }

        GUILayout.EndHorizontal();

        GUILayout.Space(100);

        if (GUILayout.Button("ЗАКРЫТЬ", buttonStyle, GUILayout.Height(100)))
        {
            showSettings = false;
        }

        GUILayout.EndVertical();
        GUI.DragWindow();
    }

    void RecordsWindow(int windowID)
    {
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 48;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;

        GUIStyle textStyle = new GUIStyle(GUI.skin.label);
        textStyle.fontSize = 40;

        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 44;
        buttonStyle.fontStyle = FontStyle.Bold;

        GUILayout.BeginVertical();
        GUILayout.Space(40);

        GUILayout.BeginHorizontal();
        GUILayout.Label("МЕСТО", titleStyle, GUILayout.Width(200));
        GUILayout.Label("ИМЯ", titleStyle, GUILayout.Width(350));
        GUILayout.Label("ОЧКИ", titleStyle, GUILayout.Width(250));
        GUILayout.Label("ВРЕМЯ", titleStyle, GUILayout.Width(250));
        GUILayout.Label("УРОВЕНЬ", titleStyle, GUILayout.Width(250));
        GUILayout.EndHorizontal();

        GUILayout.Space(30);

        for (int i = 0; i < Mathf.Min(10, records.Count); i++)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label((i + 1).ToString(), textStyle, GUILayout.Width(200));
            GUILayout.Label(records[i].playerName, textStyle, GUILayout.Width(350));
            GUILayout.Label(records[i].score.ToString(), textStyle, GUILayout.Width(250));
            GUILayout.Label(records[i].time.ToString("F1") + " сек", textStyle, GUILayout.Width(250));
            string levelName = records[i].level == 0 ? "ОБУЧЕНИЕ" : (records[i].level == 1 ? "УРОВЕНЬ 1" : "УРОВЕНЬ 2");
            GUILayout.Label(levelName, textStyle, GUILayout.Width(250));
            GUILayout.EndHorizontal();
        }

        if (records.Count == 0)
        {
            GUILayout.Space(120);
            GUILayout.Label("ПОКА НЕТ РЕКОРДОВ", titleStyle);
        }

        GUILayout.Space(60);

        if (GUILayout.Button("ЗАКРЫТЬ", buttonStyle, GUILayout.Height(100)))
        {
            showRecords = false;
        }

        GUILayout.EndVertical();
        GUI.DragWindow();
    }

    void ExitGame()
    {
        PlayerPrefs.Save();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}