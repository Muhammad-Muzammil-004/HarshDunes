using UnityEngine;

public class StartMenuMusic : MonoBehaviour
{
    void Start()
    {
        AudioManager.instance.PlayMusic("MainTheme");
    }
}
