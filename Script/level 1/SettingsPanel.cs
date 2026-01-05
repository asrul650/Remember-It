using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class SettingsPanel : MonoBehaviour
{
    [Header("Settings UI")]
    public GameObject settingsPanel; // Panel utama settings
    public Button settingsButton; // Tombol garis 3 (hamburger menu)
    public Button closeSettingsButton; // Tombol close settings
    public Button audioToggleButton; // Tombol toggle audio
    public Button exitButton; // Tombol exit
    
    [Header("Audio Settings")]
    public TextMeshProUGUI audioStatusText; // Text untuk status audio (ON/OFF)
    private bool isAudioOn = true;
    
    [Header("Audio Source")]
    public AudioSource backgroundMusic; // Audio source untuk background music (optional)
    
    void Start()
    {
        // Setup button listeners
        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OpenSettings);
        }
        
        if (closeSettingsButton != null)
        {
            closeSettingsButton.onClick.AddListener(CloseSettings);
        }
        
        if (audioToggleButton != null)
        {
            audioToggleButton.onClick.AddListener(ToggleAudio);
        }
        
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(ExitGame);
        }
        
        // Sembunyikan settings panel saat start
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
        
        // Update audio status
        UpdateAudioStatus();
    }
    
    // Method untuk buka settings
    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }
    
    // Method untuk tutup settings
    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }
    
    // Method untuk toggle audio
    public void ToggleAudio()
    {
        isAudioOn = !isAudioOn;
        
        // Set volume audio
        if (backgroundMusic != null)
        {
            backgroundMusic.volume = isAudioOn ? 1f : 0f;
        }
        
        // Set volume global (untuk semua audio)
        AudioListener.volume = isAudioOn ? 1f : 0f;
        
        UpdateAudioStatus();
    }
    
    // Method untuk update text status audio
    void UpdateAudioStatus()
    {
        if (audioStatusText != null)
        {
            audioStatusText.text = isAudioOn ? "Audio: ON" : "Audio: OFF";
        }
    }
    
    // Method untuk exit game
    public void ExitGame()
    {
        // Bisa kembali ke main menu atau quit aplikasi
        // Pilih salah satu:
        
        // Option 1: Kembali ke Welcome/Main Menu scene
        SceneManager.LoadScene("Welcome");
        
        // Option 2: Quit aplikasi (untuk build)
        // Application.Quit();
    }
}

