using UnityEngine;

[System.Serializable]
public class Sound
{
    public string name; // The name to call this sound
    public AudioClip clip; // The audio file

    [Range(0f, 1f)]
    public float volume = 0.7f;
    [Range(0.1f, 3f)]
    public float pitch = 1f;

    public bool loop = false;

    [HideInInspector]
    public AudioSource source; // The source that will play this sound
}