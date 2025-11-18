using UnityEngine;
using UnityEngine.SceneManagement;

public class Level3SceneLoader : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        SceneManager.LoadScene("Level3");
    }
}
