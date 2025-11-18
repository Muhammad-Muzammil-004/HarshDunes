using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    private AudioSource sfxSource;   // For one-shot sound effects
    private AudioSource musicSource; // For background music

    [Header("Sound Effects")]
    public AudioClip[] hitSounds;
    public AudioClip[] punchWhooshes;
    public AudioClip koSound;

    [Header("Music")]
    public AudioClip backgroundMusic; // Add your looping music here
    public float musicVolume = 0.5f;  // Adjust in Inspector

    void Awake()
    {
        // Singleton setup
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // --- Set up audio sources ---
        sfxSource = gameObject.AddComponent<AudioSource>();
        musicSource = gameObject.AddComponent<AudioSource>();

        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.playOnAwake = false; // We'll start it manually
    }

    void Start()
    {
        // Automatically start background music if assigned
        if (backgroundMusic != null)
        {
            PlayMusic(backgroundMusic);
        }
    }

    // --- Public methods ---

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void PlayHitSound()
    {
        if (hitSounds.Length == 0) return;

        AudioClip clip = hitSounds[Random.Range(0, hitSounds.Length)];
        sfxSource.pitch = Random.Range(0.95f, 1.05f);
        sfxSource.PlayOneShot(clip);
    }

    public void PlayWhooshSound()
    {
        if (punchWhooshes.Length == 0) return;

        AudioClip clip = punchWhooshes[Random.Range(0, punchWhooshes.Length)];
        sfxSource.pitch = Random.Range(0.9f, 1.1f);
        sfxSource.PlayOneShot(clip);
    }

    public void PlayKOSound()
    {
        if (koSound != null)
            sfxSource.PlayOneShot(koSound);
    }
}
