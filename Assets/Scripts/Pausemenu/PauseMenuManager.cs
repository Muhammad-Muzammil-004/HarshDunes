using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    public void OnResumeClick()
    {
        Time.timeScale = 0;
        SceneManager.UnloadSceneAsync("PauseMenu");
    }

}
