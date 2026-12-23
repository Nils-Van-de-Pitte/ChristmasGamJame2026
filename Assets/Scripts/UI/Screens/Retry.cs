using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI.Screens
{
    public class Retry : MonoBehaviour
    {
        [SerializeField] private Canvas canvas;
        
        public void LoadGame()
        {
            Time.timeScale = 1;
            SceneManager.LoadScene("GameLevel");
        }

        public void StartGame()
        {
            SceneManager.LoadScene("GameLevel");
            canvas.enabled = false;
        }

        public void ExitGame()
        {
            Application.Quit();
        }
    }
}
