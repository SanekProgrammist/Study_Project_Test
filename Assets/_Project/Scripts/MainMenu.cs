using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene("Zadanie6");
    }

    public void Exit()
    {
        Application.Quit();
        Debug.Log("Вы вышли.");
    }
}
