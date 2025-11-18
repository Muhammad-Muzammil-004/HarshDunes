using UnityEngine;
using UnityEngine.SceneManagement;

public class Load2Loader : MonoBehaviour
{
    [Header("Scene to load after dialogue ends of Level 1")]
    public string nextSceneName; 

    private bool levelLoaded = false;

    public void LoadNextLevel()
    {
        if (levelLoaded) return; 

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            // if(nextSceneName == "EndGameScene")
            // {
            //     Cursor.lockState = CursorLockMode.None;
            //     Cursor.visible = true;
            // }
            SceneManager.LoadScene(nextSceneName);
            levelLoaded = true;
        }
        else
        {
            Debug.LogWarning("Next scene name is not set in Load2Loader!");
        }
    }
}
