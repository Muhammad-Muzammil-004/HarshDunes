using UnityEngine;
using UnityEngine.SceneManagement; // needed for scene loading

public class SceneLoader : MonoBehaviour
{
    // Load by scene name
    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // Or load by scene build index
    public void LoadSceneByIndex(int sceneIndex)
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(sceneIndex);
    }

    // Optional: Quit the game
    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}
