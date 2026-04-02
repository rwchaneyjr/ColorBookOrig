using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneButtonLoader : MonoBehaviour
{
    [Header("Set these in Inspector")]
    public string startSceneName = "ColoringScene";
    public string endSceneName = "EndScene";
    public string menuSceneName = "MenuScene";

    // ---- Buttons you can wire ----

    // Menu -> Coloring
    public void StartGame()
    {
        LoadByName(startSceneName);
    }

    // Coloring -> End
    public void FinishColoring()
    {
        LoadByName(endSceneName);
    }

    // End -> Menu (optional)
    public void BackToMenu()
    {
        LoadByName(menuSceneName);
    }

    // Quit (optional)
    public void QuitGame()
    {
        Application.Quit();
    }

    // ---- Helper ----
    void LoadByName(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("Scene name is empty. Set it in Inspector.");
            return;
        }

        SceneManager.LoadScene(sceneName);
    }
}
