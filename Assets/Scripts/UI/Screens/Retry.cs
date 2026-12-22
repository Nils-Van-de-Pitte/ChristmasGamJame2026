using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI.Screens
{
    public class Retry : MonoBehaviour
    {
        public void LoadGame()
        {
            SceneManager.LoadScene("GameLevel");
        }
    }
}
