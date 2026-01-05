using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Script untuk memutar sound effect saat button diklik
/// Attach script ini ke Button GameObject
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioClip clickSound; // Audio clip untuk button click sound
    
    [Header("Audio Source Settings")]
    public bool useSharedAudioSource = true; // Gunakan AudioSource dari AudioManager (recommended)
    public AudioSource audioSource; // AudioSource khusus untuk button ini (jika useSharedAudioSource = false)
    
    [Header("Volume Settings")]
    [Range(0f, 1f)]
    public float volume = 1f; // Volume sound effect (0-1)
    
    private Button button;
    
    void Awake()
    {
        // Get Button component
        button = GetComponent<Button>();
        
        if (button == null)
        {
            Debug.LogError($"[ButtonSound] Button component tidak ditemukan di {gameObject.name}!");
            return;
        }
        
        // Setup AudioSource jika tidak menggunakan shared AudioSource
        if (!useSharedAudioSource && audioSource == null)
        {
            // Coba cari AudioSource di GameObject ini
            audioSource = GetComponent<AudioSource>();
            
            // Jika tidak ada, buat baru
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
                audioSource.volume = volume;
            }
        }
    }
    
    void Start()
    {
        // Add listener untuk button click
        if (button != null)
        {
            button.onClick.AddListener(PlayClickSound);
        }
    }
    
    void OnDestroy()
    {
        // Remove listener saat object di-destroy
        if (button != null)
        {
            button.onClick.RemoveListener(PlayClickSound);
        }
    }
    
    /// <summary>
    /// Method untuk memutar sound effect saat button diklik
    /// </summary>
    public void PlayClickSound()
    {
        if (clickSound == null)
        {
            Debug.LogWarning($"[ButtonSound] Click sound tidak di-assign di {gameObject.name}!");
            return;
        }
        
        // Gunakan AudioManager jika available
        if (useSharedAudioSource)
        {
            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlaySFX(clickSound, volume);
            }
            else
            {
                // Fallback: gunakan AudioSource lokal jika AudioManager tidak ada
                Debug.LogWarning($"[ButtonSound] AudioManager tidak ditemukan! Menggunakan AudioSource lokal untuk {gameObject.name}");
                PlayLocalSound();
            }
        }
        else
        {
            // Gunakan AudioSource lokal
            PlayLocalSound();
        }
    }
    
    /// <summary>
    /// Method untuk memutar sound menggunakan AudioSource lokal
    /// </summary>
    void PlayLocalSound()
    {
        if (audioSource == null)
        {
            Debug.LogError($"[ButtonSound] AudioSource tidak ditemukan di {gameObject.name}!");
            return;
        }
        
        audioSource.PlayOneShot(clickSound, volume);
    }
}

