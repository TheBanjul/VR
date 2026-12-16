using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    [SerializeField] private string sceneName;

    public void LoadScene()
    {
        SceneManager.LoadScene(sceneName);
    }

    //gives the ability to select a letter in needed
    public static int selectedLetter = -1;

    public void LoadLetterLevel(int letterIndex)
    {
        selectedLetter = letterIndex;
        SceneManager.LoadScene("Levels");
    }
    // quit game
    public void QuitGame()
    {
        Application.Quit();
    }

}