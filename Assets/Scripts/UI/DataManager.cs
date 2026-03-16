using System;
using System.IO;
using UnityEngine;

public class DataManager : MonoBehaviour {
    public static DataManager instance;

    public string playerName;
    public int playerScore;
    public string topPlayerName;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        LoadTopScore();
    }

    public void SavePlayerName(string name)
    {
        playerName = name;
    }
    public void SaveTopScore()
    {
        SavedData data = new SavedData();
        data.savedTopScore = playerScore;
        data.savePlayerName = playerName;
        string json = JsonUtility.ToJson(data);

        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }

    public void LoadTopScore()
    {
        string path = Application.persistentDataPath + "/savefile.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SavedData data = JsonUtility.FromJson<SavedData>(json);

            topPlayerName = data.savePlayerName;
            playerScore = data.savedTopScore;
        }
    }

    [Serializable]
    class SavedData
    {
        public string savePlayerName;
        public int savedTopScore;
    }
}
