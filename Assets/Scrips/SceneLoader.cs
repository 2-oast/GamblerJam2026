using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Screen.SetResolution(1920, 1080, FullScreenMode.Windowed);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Main Level");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
