using UnityEngine;
using UnityEngine.SceneManagement;

public class ToMenuController : MonoBehaviour
{
    public string menusSceneName = "MainMenu";

   public void OpenMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menusSceneName);
    }
}
