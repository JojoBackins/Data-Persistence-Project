using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class GameManager : MonoBehaviour {
    public static GameManager instance;

    public Text scoreText;
    public string playerName;
    public int playerScore;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddScore (int points)
    {
        playerScore += points;
        Debug.Log($"Score: {playerScore}");
    }


}
