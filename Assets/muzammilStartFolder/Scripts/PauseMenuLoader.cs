using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuLoader : MonoBehaviour
{
    public string pauseMenuScene = "PauseMenuByMuzammil"; // name of your pause menu scene
    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isPaused)
            {
                LoadPauseMenu();
            }
            else
            {
                ResumeGame();
            }
        }
    }

    void LoadPauseMenu()
    {
        isPaused = true;
        Time.timeScale = 0f; // freeze gameplay
        SceneManager.LoadScene(pauseMenuScene, LoadSceneMode.Additive);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        SceneManager.UnloadSceneAsync(pauseMenuScene);
        Cursor.lockState = CursorLockMode.Locked;
    }
}
