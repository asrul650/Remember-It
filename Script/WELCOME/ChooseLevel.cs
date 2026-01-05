using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ChooseLevel : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject chapterSelectPanel; // Panel untuk memilih chapter
    public GameObject levelSelectPanel; // Panel untuk memilih level (muncul setelah klik chapter)
    
    [Header("Chapter Buttons")]
    public Button chapter1Button; // Tombol Chapter 1
    public Button chapter2Button; // Tombol Chapter 2
    
    [Header("Level Buttons")]
    public Button level1Button; // Tombol Level 1 (Chapter 1)
    public Button level2Button; // Tombol Level 2 (Chapter 1)
    public Button level3Button; // Tombol Level 3 (Chapter 2)
    public Button level4Button; // Tombol Level 4 (Chapter 2)
    
    [Header("Back Buttons")]
    public Button backToMainMenuButton; // Tombol kembali ke Main Menu (dari chapter select)
    public Button backToChapterSelectButton; // Tombol kembali ke Chapter Select (dari level select)
    
    [Header("Scene Names")]
    public string mainMenuScene = "Welcome"; // Scene Main Menu (nama scene Main Menu Anda)
    public string[] levelScenes = { "Level 1", "Level 2", "Level 3", "Level 4" }; // Scene untuk setiap level
    
    [Header("Chapter Configuration")]
    public int requiredTotalScoreChapter1 = 200; // Total score Chapter 1 (Level 1 + Level 2) untuk unlock Chapter 2
    
    private int selectedChapter = 0; // Chapter yang sedang dipilih (1 atau 2)
    
    void Start()
    {
        SetupButtons();
        
        // Tampilkan chapter select panel, sembunyikan level select panel
        if (chapterSelectPanel != null)
            chapterSelectPanel.SetActive(true);
        
        if (levelSelectPanel != null)
            levelSelectPanel.SetActive(false);
        
        // Update status chapter buttons
        UpdateChapterButtons();
    }
    
    void SetupButtons()
    {
        // Chapter Buttons
        if (chapter1Button != null)
            chapter1Button.onClick.AddListener(() => OnChapterClicked(1));
        
        if (chapter2Button != null)
            chapter2Button.onClick.AddListener(() => OnChapterClicked(2));
        
        // Level Buttons
        if (level1Button != null)
            level1Button.onClick.AddListener(() => OnLevelClicked(1));
        
        if (level2Button != null)
            level2Button.onClick.AddListener(() => OnLevelClicked(2));
        
        if (level3Button != null)
            level3Button.onClick.AddListener(() => OnLevelClicked(3));
        
        if (level4Button != null)
            level4Button.onClick.AddListener(() => OnLevelClicked(4));
        
        // Back Buttons
        if (backToMainMenuButton != null)
            backToMainMenuButton.onClick.AddListener(OnBackToMainMenu);
        
        if (backToChapterSelectButton != null)
            backToChapterSelectButton.onClick.AddListener(OnBackToChapterSelect);
    }
    
    void UpdateChapterButtons()
    {
        // Chapter 1 selalu unlocked
        if (chapter1Button != null)
        {
            chapter1Button.interactable = true;
            
            // Update text jika ada TextMeshProUGUI
            TextMeshProUGUI chapter1Text = chapter1Button.GetComponentInChildren<TextMeshProUGUI>();
            if (chapter1Text != null)
            {
                chapter1Text.text = "Chapter 1";
            }
        }
        
        // Chapter 2: Cek apakah unlocked
        bool chapter2Unlocked = IsChapter2Unlocked();
        if (chapter2Button != null)
        {
            chapter2Button.interactable = chapter2Unlocked;
            
            // Update text jika ada TextMeshProUGUI
            TextMeshProUGUI chapter2Text = chapter2Button.GetComponentInChildren<TextMeshProUGUI>();
            if (chapter2Text != null)
            {
                if (chapter2Unlocked)
                {
                    chapter2Text.text = "Chapter 2";
                }
                else
                {
                    int level1Score = PlayerPrefs.GetInt("TotalScore_Level1", 0);
                    int level2Score = PlayerPrefs.GetInt("TotalScore_Level2", 0);
                    int chapter1Total = level1Score + level2Score;
                    int remainingPoints = requiredTotalScoreChapter1 - chapter1Total;
                    chapter2Text.text = $"Chapter 2\n(Butuh {remainingPoints} point)";
                }
            }
        }
    }
    
    bool IsChapter2Unlocked()
    {
        int level1Score = PlayerPrefs.GetInt("TotalScore_Level1", 0);
        int level2Score = PlayerPrefs.GetInt("TotalScore_Level2", 0);
        int chapter1Total = level1Score + level2Score;
        
        return chapter1Total >= requiredTotalScoreChapter1;
    }
    
    void OnChapterClicked(int chapterNumber)
    {
        // Chapter 1 selalu bisa diklik
        if (chapterNumber == 1)
        {
            selectedChapter = 1;
            ShowLevelSelectPanel(1);
        }
        // Chapter 2: Cek apakah unlocked
        else if (chapterNumber == 2)
        {
            if (IsChapter2Unlocked())
            {
                selectedChapter = 2;
                ShowLevelSelectPanel(2);
            }
            else
            {
                Debug.Log($"Chapter 2 masih terkunci! Butuh total {requiredTotalScoreChapter1} point di Chapter 1");
                // Bisa tambahkan feedback visual di sini (misalnya shake button, play sound, dll)
            }
        }
    }
    
    void ShowLevelSelectPanel(int chapterNumber)
    {
        // Sembunyikan chapter select panel
        if (chapterSelectPanel != null)
            chapterSelectPanel.SetActive(false);
        
        // Tampilkan level select panel
        if (levelSelectPanel != null)
            levelSelectPanel.SetActive(true);
        
        // Aktifkan level buttons sesuai chapter
        if (chapterNumber == 1)
        {
            // Chapter 1: Level 1 dan Level 2
            if (level1Button != null) level1Button.gameObject.SetActive(true);
            if (level2Button != null) level2Button.gameObject.SetActive(true);
            if (level3Button != null) level3Button.gameObject.SetActive(false);
            if (level4Button != null) level4Button.gameObject.SetActive(false);
        }
        else if (chapterNumber == 2)
        {
            // Chapter 2: Level 3 dan Level 4
            if (level1Button != null) level1Button.gameObject.SetActive(false);
            if (level2Button != null) level2Button.gameObject.SetActive(false);
            if (level3Button != null) level3Button.gameObject.SetActive(true);
            if (level4Button != null) level4Button.gameObject.SetActive(true);
        }
        
        Debug.Log($"[ChooseLevel] Showing levels for Chapter {chapterNumber}");
    }
    
    void OnLevelClicked(int levelNumber)
    {
        // levelNumber adalah 1-based (1, 2, 3, 4)
        if (levelNumber >= 1 && levelNumber <= levelScenes.Length)
        {
            string sceneName = levelScenes[levelNumber - 1];
            
            if (!string.IsNullOrEmpty(sceneName))
            {
                Debug.Log($"[ChooseLevel] Loading Level {levelNumber}: {sceneName}");
                SceneManager.LoadScene(sceneName);
            }
            else
            {
                Debug.LogWarning($"[ChooseLevel] Scene name untuk Level {levelNumber} belum di-set!");
            }
        }
        else
        {
            Debug.LogWarning($"[ChooseLevel] Level number {levelNumber} tidak valid!");
        }
    }
    
    void OnBackToMainMenu()
    {
        Debug.Log("[ChooseLevel] Returning to Main Menu");
        
        if (!string.IsNullOrEmpty(mainMenuScene))
        {
            SceneManager.LoadScene(mainMenuScene);
        }
        else
        {
            Debug.LogWarning("[ChooseLevel] Main Menu Scene name belum di-set!");
        }
    }
    
    void OnBackToChapterSelect()
    {
        Debug.Log("[ChooseLevel] Returning to Chapter Select");
        
        // Sembunyikan level select panel
        if (levelSelectPanel != null)
            levelSelectPanel.SetActive(false);
        
        // Tampilkan chapter select panel
        if (chapterSelectPanel != null)
            chapterSelectPanel.SetActive(true);
        
        selectedChapter = 0;
    }
}

