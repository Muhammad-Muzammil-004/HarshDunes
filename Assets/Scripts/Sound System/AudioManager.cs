using UnityEngine;
using System.Collections.Generic;
using System;

public class AudioManager : MonoBehaviour
{
    // Singleton pattern
    public static AudioManager instance;

    // Separate sources for music and sound effects (SFX)
    // This allows you to change music volume independently of SFX volume
    public AudioSource musicSource;
    public AudioSource sfxSource;

    // Array of all sounds you can play
    public Sound[] sounds;

    // A dictionary for quick lookup of sounds by name
    private Dictionary<string, Sound> soundMap;

    void Awake()
    {
        // Implement the Singleton pattern
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Persist across scenes
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Initialize the sound map for quick lookups
        soundMap = new Dictionary<string, Sound>();
        foreach (Sound s in sounds)
        {
            if (!soundMap.ContainsKey(s.name))
            {
                soundMap.Add(s.name, s);
            }
            else
            {
                Debug.LogWarning("AudioManager: Duplicate sound name found: " + s.name);
            }
        }
    }

    // --- Public Methods to Play Sounds ---

    // Play a one-shot sound effect
    public void PlaySFX(string name)
    {
        if (soundMap.TryGetValue(name, out Sound sound))
        {
            // Use PlayOneShot for SFX so they can overlap
            sfxSource.PlayOneShot(sound.clip, sound.volume);
        }
        else
        {
            Debug.LogWarning("AudioManager: Sound not found: " + name);
        }
    }

    // Play or change the background music
    public void PlayMusic(string name)
    {
        if (soundMap.TryGetValue(name, out Sound sound))
        {
            // Stop current music and play new one
            musicSource.Stop();
            musicSource.clip = sound.clip;
            musicSource.volume = sound.volume;
            musicSource.pitch = sound.pitch;
            musicSource.loop = sound.loop;
            musicSource.Play();
        }
        else
        {
            Debug.LogWarning("AudioManager: Sound not found: " + name);
        }
    }

    // Call this from a start-up script (e.g., GameManager)
    public void StartLevelMusic()
    {
        PlayMusic("MainTheme"); // Assuming you have a sound named "MainTheme"
    }
}