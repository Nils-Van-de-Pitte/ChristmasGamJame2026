using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMenu : MonoBehaviour
{
    private const string GameNameScene = "GameLevel";
    private const string MainMenuScene = "Menus";

    public void Play()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(GameNameScene);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(MainMenuScene);
    }
}
