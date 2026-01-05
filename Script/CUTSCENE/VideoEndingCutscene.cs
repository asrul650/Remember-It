using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Script sederhana untuk video ending cutscene
/// - Memutar video otomatis saat Start
/// - Menampilkan button "Kembali" setelah video selesai
/// - Button "Kembali" kembali ke Main Menu
/// </summary>
public class VideoEndingCutscene : MonoBehaviour
{
    [Header("Video Settings")]
    public VideoPlayer videoPlayer; // VideoPlayer component
    public VideoClip endingVideo; // Video ending (drag video file ke sini)
    
    [Header("UI")]
    public Button kembaliButton; // Button untuk kembali ke Main Menu
    public string mainMenuScene = "Welcome"; // Scene Main Menu
    
    void Start()
    {
        // Setup video
        if (videoPlayer == null)
        {
            videoPlayer = GetComponent<VideoPlayer>();
        }
        
        if (videoPlayer == null)
        {
            Debug.LogError("[VideoEndingCutscene] VideoPlayer tidak ditemukan! Pastikan VideoPlayer component sudah di-attach.");
            return;
        }
        
        // Set video clip
        if (endingVideo != null)
        {
            videoPlayer.clip = endingVideo;
        }
        else
        {
            Debug.LogError("[VideoEndingCutscene] Ending Video tidak di-assign! Silakan assign video file di Inspector.");
        }
        
        // Setup button (sembunyikan dulu)
        if (kembaliButton != null)
        {
            kembaliButton.gameObject.SetActive(false);
            
            // Setup button click
            kembaliButton.onClick.RemoveAllListeners();
            kembaliButton.onClick.AddListener(OnKembaliClicked);
        }
        
        // Setup event saat video selesai
        videoPlayer.loopPointReached += OnVideoFinished;
        
        // Mulai video
        if (endingVideo != null)
        {
            videoPlayer.Play();
            Debug.Log("[VideoEndingCutscene] Video ending dimulai...");
        }
    }
    
    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("[VideoEndingCutscene] Video selesai! Menampilkan button kembali...");
        
        // Tampilkan button kembali
        if (kembaliButton != null)
        {
            kembaliButton.gameObject.SetActive(true);
        }
    }
    
    void OnKembaliClicked()
    {
        Debug.Log("[VideoEndingCutscene] Kembali ke Main Menu...");
        
        // Load Main Menu
        SceneManager.LoadScene(mainMenuScene);
    }
    
    void OnDestroy()
    {
        // Cleanup
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }
}
