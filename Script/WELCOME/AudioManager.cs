using UnityEngine;

/// <summary>
/// AudioManager untuk mengelola semua audio di game (Music, SFX)
/// Singleton pattern - hanya ada 1 instance di scene
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    
    [Header("Audio Sources")]
    public AudioSource musicSource; // AudioSource untuk background music
    public AudioSource sfxSource; // AudioSource untuk sound effects
    
    [Header("Volume Settings")]
    [Range(0f, 1f)]
    public float masterVolume = 1f;
    [Range(0f, 1f)]
    public float musicVolume = 1f;
    [Range(0f, 1f)]
    public float sfxVolume = 1f;
    
    void Awake()
    {
        // Singleton pattern
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Setup AudioSources jika belum ada
            SetupAudioSources();
            
            // Load volume settings dari PlayerPrefs
            LoadVolumeSettings();
        }
        else
        {
            // Jika sudah ada instance, destroy duplicate
            Destroy(gameObject);
        }
    }
    
    void SetupAudioSources()
    {
        // Setup Music AudioSource
        if (musicSource == null)
        {
            GameObject musicObj = new GameObject("MusicSource");
            musicObj.transform.SetParent(transform);
            musicSource = musicObj.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }
        
        // Setup SFX AudioSource
        if (sfxSource == null)
        {
            GameObject sfxObj = new GameObject("SFXSource");
            sfxObj.transform.SetParent(transform);
            sfxSource = sfxObj.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }
        
        // Update volume
        UpdateVolumes();
    }
    
    /// <summary>
    /// Play background music
    /// </summary>
    public void PlayMusic(AudioClip musicClip, bool loop = true)
    {
        if (musicSource == null || musicClip == null) return;
        
        musicSource.clip = musicClip;
        musicSource.loop = loop;
        musicSource.Play();
    }
    
    /// <summary>
    /// Stop background music
    /// </summary>
    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }
    
    /// <summary>
    /// Play sound effect (SFX)
    /// </summary>
    public void PlaySFX(AudioClip sfxClip, float volumeMultiplier = 1f)
    {
        if (sfxSource == null || sfxClip == null) return;
        
        float finalVolume = sfxVolume * masterVolume * volumeMultiplier;
        sfxSource.PlayOneShot(sfxClip, finalVolume);
    }
    
    /// <summary>
    /// Set Master Volume
    /// </summary>
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        UpdateVolumes();
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
        PlayerPrefs.Save();
    }
    
    /// <summary>
    /// Set Music Volume
    /// </summary>
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        UpdateVolumes();
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.Save();
    }
    
    /// <summary>
    /// Set SFX Volume
    /// </summary>
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        UpdateVolumes();
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.Save();
    }
    
    /// <summary>
    /// Update semua volume berdasarkan settings
    /// </summary>
    void UpdateVolumes()
    {
        if (musicSource != null)
        {
            musicSource.volume = musicVolume * masterVolume;
        }
        
        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume * masterVolume;
        }
        
        // Update AudioListener volume juga
        AudioListener.volume = masterVolume;
    }
    
    /// <summary>
    /// Load volume settings dari PlayerPrefs
    /// </summary>
    void LoadVolumeSettings()
    {
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        UpdateVolumes();
    }
}

