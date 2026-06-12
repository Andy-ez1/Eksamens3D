using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void LoadUI()
    {
        SceneManager.LoadScene("UI");
    }

    public void LoadPinball()
    {
        SceneManager.LoadScene("Pinball");
    }

    public void LoadRandom()
    {
        SceneManager.LoadScene("Random");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}