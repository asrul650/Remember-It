using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class Welcome : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject mainMenuPanel;
    public GameObject chapterSelectPanel;
    public GameObject settingsPanel;
    
    [Header("Main Menu Buttons")]
    public Button playButton;
    public Button chapterSelectButton;
    public Button settingsButton;
    public Button exitButton;
    
    [Header("Chapter Select UI")]
    public Button[] chapterButtons; // Array untuk tombol chapter (Chapter 1, 2)
    public TextMeshProUGUI[] chapterStatusTexts; // Status text untuk setiap chapter
    public Button backFromChapterSelectButton;
    
    [Header("Settings UI")]
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Button backFromSettingsButton;
    
    [Header("Scene Names")]
    public string openingCutsceneScene = "OpeningCutscene1"; // Opening Cutscene pertama
    public string chooseLevelScene = "Choose Level"; // Scene untuk Choose Level (nama scene dengan spasi)
    public string settingsScene = "Settings"; // Scene untuk Settings
    public string[] chapterCutsceneScenes = { "Chapter1Cutscene", "Chapter2Cutscene" }; // Hanya 2 chapter
    public string[] levelScenes = { "Level 1", "Level 2", "Level 3", "Level 4" }; // Hanya 4 level
    
    [Header("Chapter Configuration")]
    public int[] levelsPerChapter = { 2, 2 }; // Level 1-2 = Chapter 1, Level 3-4 = Chapter 2
    public int requiredScorePerLevel = 100; // Score minimum per level (untuk completed status)
    public int requiredTotalScoreChapter1 = 200; // Total score Chapter 1 (Level 1 + Level 2) untuk unlock Chapter 2
    public int requiredTotalScoreChapter2 = 200; // Total score Chapter 2 (Level 3 + Level 4) untuk unlock Chapter 3 (jika ada)
    
    private const string HAS_PLAYED_BEFORE_KEY = "HasPlayedBefore";
    private const string LAST_COMPLETED_LEVEL_KEY = "LastCompletedLevel";
    
    void Start()
    {
        // Reset semua panel terlebih dahulu (pastikan state bersih)
        ResetAllPanels();
        
        SetupButtons();
        UpdateChapterButtons();
        LoadSettings();
        
        // Tampilkan main menu panel, sembunyikan yang lain
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (chapterSelectPanel != null) chapterSelectPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        
        Debug.Log("[Welcome] Scene loaded - Main Menu panel activated");
    }
    
    /// <summary>
    /// Reset semua panel ke state awal (semua tersembunyi kecuali main menu)
    /// </summary>
    void ResetAllPanels()
    {
        // Sembunyikan semua panel dulu
        if (chapterSelectPanel != null) chapterSelectPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        
        // Pastikan main menu panel aktif
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        
        Debug.Log("[Welcome] All panels reset");
    }
    
    void SetupButtons()
    {
        // Main Menu Buttons
        if (playButton != null)
            playButton.onClick.AddListener(OnPlayClicked);
        
        if (chapterSelectButton != null)
            chapterSelectButton.onClick.AddListener(OnChapterSelectClicked);
        
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OnSettingsClicked);
        
        if (exitButton != null)
            exitButton.onClick.AddListener(OnExitClicked);
        
        // Chapter Select Buttons
        if (chapterButtons != null && chapterButtons.Length >= 2)
        {
            for (int i = 0; i < chapterButtons.Length; i++)
            {
                int chapterIndex = i; // Capture untuk closure
                if (chapterButtons[i] != null)
                    chapterButtons[i].onClick.AddListener(() => OnChapterClicked(chapterIndex));
            }
        }
        
        if (backFromChapterSelectButton != null)
            backFromChapterSelectButton.onClick.AddListener(OnBackFromChapterSelect);
        
        // Settings Buttons
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        
        if (musicVolumeSlider != null)
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
        
        if (backFromSettingsButton != null)
            backFromSettingsButton.onClick.AddListener(OnBackFromSettings);
    }
    
    // Method untuk Play Button
    // ALUR: Play Button → Opening Cutscene → Level 1
    void OnPlayClicked()
    {
        // Selalu ke Opening Cutscene (cerita Nara)
        LoadScene(openingCutsceneScene);
    }
    
    // Method untuk Chapter Select / Choose Level Button
    // ALUR: Choose Level Button → ChooseLevel Scene
    void OnChapterSelectClicked()
    {
        Debug.Log($"[Welcome] Choose Level button clicked. Loading scene: {chooseLevelScene}");
        
        // Load scene ChooseLevel
        if (string.IsNullOrEmpty(chooseLevelScene))
        {
            Debug.LogError("[Welcome] Choose Level Scene name is empty! Please assign it in Inspector.");
            return;
        }
        
        LoadScene(chooseLevelScene);
    }
    
    // Method untuk Settings Button
    // ALUR: Settings Button → Settings Scene
    void OnSettingsClicked()
    {
        // Load scene Settings
        LoadScene(settingsScene);
    }
    
    // Method untuk Exit Button
    void OnExitClicked()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
    
    // Method untuk Chapter Button Clicked
    void OnChapterClicked(int chapterIndex)
    {
        // chapterIndex adalah 0-based (0 = Chapter 1, 1 = Chapter 2, dst.)
        int chapterNumber = chapterIndex + 1;
        
        if (IsChapterUnlocked(chapterNumber))
        {
            // Load cutscene chapter tersebut
            if (chapterIndex < chapterCutsceneScenes.Length)
            {
                LoadScene(chapterCutsceneScenes[chapterIndex]);
            }
        }
        else
        {
            // Tampilkan pesan yang lebih informatif
            if (chapterNumber == 2)
            {
                int level1Score = PlayerPrefs.GetInt("TotalScore_Level1", 0);
                int level2Score = PlayerPrefs.GetInt("TotalScore_Level2", 0);
                int chapter1Total = level1Score + level2Score;
                Debug.Log($"Chapter 2 masih terkunci! Butuh total {requiredTotalScoreChapter1} point di Chapter 1 (Saat ini: {chapter1Total} point)");
            }
            else
            {
                Debug.Log("Chapter " + chapterNumber + " masih terkunci! Selesaikan chapter sebelumnya terlebih dahulu.");
            }
        }
    }
    
    // Method untuk Back dari Chapter Select
    void OnBackFromChapterSelect()
    {
        if (chapterSelectPanel != null)
        {
            PanelTransition chapterPanelTransition = chapterSelectPanel.GetComponent<PanelTransition>();
            if (chapterPanelTransition != null)
                chapterPanelTransition.HidePanel();
            else
                chapterSelectPanel.SetActive(false);
        }
        
        if (mainMenuPanel != null)
        {
            PanelTransition mainPanelTransition = mainMenuPanel.GetComponent<PanelTransition>();
            if (mainPanelTransition != null)
                mainPanelTransition.ShowPanel();
            else
                mainMenuPanel.SetActive(true);
        }
    }
    
    // Method untuk Back dari Settings
    void OnBackFromSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        SaveSettings();
    }
    
    // Method untuk Update Chapter Buttons (enable/disable berdasarkan unlock status)
    void UpdateChapterButtons()
    {
        if (chapterButtons == null) return;
        
        for (int i = 0; i < chapterButtons.Length; i++)
        {
            int chapterNumber = i + 1;
            bool isUnlocked = IsChapterUnlocked(chapterNumber);
            
            if (chapterButtons[i] != null)
            {
                // Cek apakah button punya ChapterButton component
                ChapterButton chapterButtonComponent = chapterButtons[i].GetComponent<ChapterButton>();
                
                if (chapterButtonComponent != null)
                {
                    // Gunakan ChapterButton component untuk update
                    chapterButtonComponent.SetUnlocked(isUnlocked);
                }
                else
                {
                    // Fallback: update button biasa
                    chapterButtons[i].interactable = isUnlocked;
                    
                    // Update status text jika ada
                    if (chapterStatusTexts != null && i < chapterStatusTexts.Length && chapterStatusTexts[i] != null)
                    {
                        if (isUnlocked)
                        {
                            chapterStatusTexts[i].text = "Chapter " + chapterNumber + " - Unlocked";
                        }
                        else
                        {
                            // Tampilkan progress untuk Chapter 2
                            if (chapterNumber == 2)
                            {
                                int level1Score = PlayerPrefs.GetInt("TotalScore_Level1", 0);
                                int level2Score = PlayerPrefs.GetInt("TotalScore_Level2", 0);
                                int chapter1Total = level1Score + level2Score;
                                chapterStatusTexts[i].text = $"Chapter 2 - Locked ({chapter1Total}/200)";
                            }
                            else
                            {
                                chapterStatusTexts[i].text = "Chapter " + chapterNumber + " - Locked";
                            }
                        }
                    }
                }
            }
        }
    }
    
    // Method untuk cek apakah chapter sudah unlocked
    bool IsChapterUnlocked(int chapterNumber)
    {
        // Chapter 1 selalu unlocked
        if (chapterNumber == 1) return true;
        
        // Chapter 2: Cek total score Chapter 1 (Level 1 + Level 2) >= 200
        if (chapterNumber == 2)
        {
            int level1Score = PlayerPrefs.GetInt("TotalScore_Level1", 0);
            int level2Score = PlayerPrefs.GetInt("TotalScore_Level2", 0);
            int chapter1Total = level1Score + level2Score;
            
            bool isUnlocked = chapter1Total >= requiredTotalScoreChapter1;
            
            if (!isUnlocked)
            {
                Debug.Log($"[CHAPTER UNLOCK] Chapter 2 LOCKED. Chapter 1 Total: {chapter1Total} (need {requiredTotalScoreChapter1})");
            }
            
            return isUnlocked;
        }
        
        // Hanya ada 2 chapter, jadi jika chapterNumber >= 3, return false
        return false;
    }
    
    // Method untuk mendapatkan level pertama di chapter
    int GetStartLevelForChapter(int chapterNumber)
    {
        int startLevel = 1;
        for (int i = 0; i < chapterNumber - 1; i++)
        {
            if (i < levelsPerChapter.Length)
                startLevel += levelsPerChapter[i];
        }
        return startLevel;
    }
    
    // Method untuk mendapatkan level terakhir di chapter
    int GetEndLevelForChapter(int chapterNumber)
    {
        int endLevel = 0;
        for (int i = 0; i < chapterNumber; i++)
        {
            if (i < levelsPerChapter.Length)
                endLevel += levelsPerChapter[i];
        }
        return endLevel;
    }
    
    // Method untuk mendapatkan chapter dari level number
    int GetChapterForLevel(int levelNumber)
    {
        int currentLevel = 1;
        for (int chapter = 1; chapter <= levelsPerChapter.Length; chapter++)
        {
            if (levelNumber >= currentLevel && levelNumber < currentLevel + levelsPerChapter[chapter - 1])
            {
                return chapter;
            }
            currentLevel += levelsPerChapter[chapter - 1];
        }
        return 1; // Default ke Chapter 1
    }
    
    // Method untuk Load Scene
    void LoadScene(string sceneName)
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            Debug.Log($"[Welcome] Attempting to load scene: '{sceneName}'");
            
            // Cek apakah scene ada di Build Settings
            bool sceneExists = false;
            string foundSceneName = "";
            
            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
                string sceneNameInBuild = System.IO.Path.GetFileNameWithoutExtension(scenePath);
                
                Debug.Log($"[Welcome] Build Settings Scene {i}: '{sceneNameInBuild}'");
                
                if (sceneNameInBuild == sceneName)
                {
                    sceneExists = true;
                    foundSceneName = sceneNameInBuild;
                    break;
                }
            }
            
            if (!sceneExists)
            {
                Debug.LogError($"[Welcome] Scene '{sceneName}' TIDAK DITEMUKAN di Build Settings!");
                Debug.LogError($"[Welcome] SOLUSI:");
                Debug.LogError($"1. Buka scene '{sceneName}' di Unity Editor");
                Debug.LogError($"2. File → Build Settings... (Ctrl+Shift+B)");
                Debug.LogError($"3. Klik 'Add Open Scenes'");
                Debug.LogError($"4. Pastikan scene '{sceneName}' muncul di daftar dan checkbox tercentang");
                Debug.LogError($"5. Pastikan nama scene di Build Settings = '{sceneName}' (sama persis, case-sensitive)");
                return; // Jangan load scene jika tidak ada di Build Settings
            }
            
            Debug.Log($"[Welcome] Scene '{foundSceneName}' found in Build Settings. Loading...");
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError("[Welcome] Scene name is empty! Cannot load scene.");
        }
    }
    
    // Settings Methods
    void LoadSettings()
    {
        if (masterVolumeSlider != null)
            masterVolumeSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        
        if (musicVolumeSlider != null)
            musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
        
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
    }
    
    void SaveSettings()
    {
        if (masterVolumeSlider != null)
            PlayerPrefs.SetFloat("MasterVolume", masterVolumeSlider.value);
        
        if (musicVolumeSlider != null)
            PlayerPrefs.SetFloat("MusicVolume", musicVolumeSlider.value);
        
        if (sfxVolumeSlider != null)
            PlayerPrefs.SetFloat("SFXVolume", sfxVolumeSlider.value);
        
        PlayerPrefs.Save();
    }
    
    void OnMasterVolumeChanged(float value)
    {
        AudioListener.volume = value;
    }
    
    void OnMusicVolumeChanged(float value)
    {
        // Implementasi music volume jika ada AudioSource untuk music
        // AudioSource musicSource = GetComponent<AudioSource>();
        // if (musicSource != null) musicSource.volume = value;
    }
    
    void OnSFXVolumeChanged(float value)
    {
        // Implementasi SFX volume jika ada AudioSource untuk SFX
        // Bisa menggunakan AudioManager atau static reference
    }
}
