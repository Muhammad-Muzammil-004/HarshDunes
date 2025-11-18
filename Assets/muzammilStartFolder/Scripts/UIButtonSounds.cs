using UnityEngine;

public class UIButtonSounds : MonoBehaviour
{
    public string clickSoundName = "Click";

    public void PlayClickSound()
    {
        AudioManager.instance.PlaySFX(clickSoundName);
    }
}
