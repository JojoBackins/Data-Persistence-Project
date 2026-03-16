using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEditor;
public class MenuManager : MonoBehaviour {

    public TMP_InputField nameInput;
    public TextMeshProUGUI playerScore;

    private string playerName;

    private void Start()
    {
        playerScore.text = $"Score {DataManager.instance.playerName} :" +
            $" {DataManager.instance.playerScore}";
    }

    public void SaveName()
    {
        DataManager.instance.SavePlayerName(nameInput.text);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }


    public void ExitGame ()
    {
        DataManager.instance.SaveTopScore();

#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
