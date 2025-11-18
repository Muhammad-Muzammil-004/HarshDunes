using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoaderTakken : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void GameSceneLoader()
    {
        SceneManager.LoadScene("Game Scene");
    }
}
