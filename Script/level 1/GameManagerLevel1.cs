using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManagerLevel1 : MonoBehaviour
{
    public static GameManagerLevel1 instance;

    [Header("Timer Settings")]
    public float memorizationTime = 10f; // Waktu untuk menghapal (10 detik)
    public float gameTime = 60f; // 1 menit = 60 detik
    public TextMeshProUGUI timerDisplay;
    [Header("Timer Visual")]
    public float memorizationFontSize = 28f; // Ukuran font saat teks Hapal
    public float gameFontSize = 32f;         // Ukuran font saat timer berjalan

    // Opsi start agar kita bisa mulai langsung di fase tertentu untuk testing
    // URUTAN: Cutscene → Instruction → Memorization → Game
    public enum StartMode { Cutscene, Instruction, Memorization, Game }
    public StartMode startMode = StartMode.Cutscene;

    [Header("Cutscene Settings")]
    public GameObject cutscenePanel;
    public TextMeshProUGUI cutsceneDialogText;
    public Button cutsceneNextButton;
    public Button cutsceneSkipButton;
    [TextArea(3, 5)]
    public string[] cutsceneDialogs = new string[] {
        "Aku melihat meja ini...",
        "Ada barang yang mengingatkanku...",
        "Dulu aku sering mengerjakan tugas di sini"
    };
    public float typingSpeed = 0.05f;
    public bool enableTypingEffect = true;

    [Header("Instruction")]
    public GameObject instructionPanel;
    public TextMeshProUGUI instructionText;
    public Button instructionStartButton;

    private bool isGameActive = false;
    private bool isMemorizationPhase = true; // Fase menghapal
    private float currentTime;
    private float memorizationTimer;

    // Cutscene typing state
    private int currentDialogIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    [Header("Game End")]
    public GameObject gameEndPanel; // Panel untuk menampilkan hasil akhir
    [Header("End Game UI Fields")]
    public TextMeshProUGUI finalScoreText;   // Skor akhir
    public Button retryButton; // Tombol untuk retry level
    public Button nextLevelButton; // Tombol untuk ke level berikutnya
    public Button settingsButton; // Tombol untuk buka settings di EndGame
    public string nextLevelSceneName = "Level 2"; // Nama scene level berikutnya
    
    [Header("Settings Panel (EndGame)")]
    public GameObject settingsPanel; // Panel untuk settings di EndGame
    public Button exitButton; // Tombol untuk exit game

    [Header("Item Tracking")]
    private int totalScore = 0; // Total score (tidak ditampilkan di Inspector)
    private int totalBarangSalah = 0; // Total item BarangSalah di scene
    private int foundBarangSalah = 0; // Item BarangSalah yang sudah ditemukan
    private int correctClicks = 0; // Item yang tidak sesuai (benar diklik)
    private int wrongClicks = 0; // Item yang sesuai (salah diklik)

    [Header("Scoring")]
    public int bonusCompleteScore = 100; // Bonus jika semua BarangSalah ditemukan
    public int penaltyPerMissedItem = 10; // Penalty per item yang belum ditemukan

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        SetupButtons();
        SetupUIReferences();
        
        // Sembunyikan settings panel saat Start
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        // FLOW URUTAN:
        // Cutscene → Instruction → Memorization → Game → EndGame

        if (startMode == StartMode.Cutscene)
        {
            // Fase 1: Cutscene (menampilkan dialog cerita)
            // Tidak ada timer, tidak ada item interaction
            StartCutscene();
        }
        else if (startMode == StartMode.Instruction)
        {
            // Fase 2: Instruction (pemain melihat items yang tersedia selama beberapa detik)
            // Tidak ada timer, tidak ada item interaction
            StartInstruction();
        }
        else if (startMode == StartMode.Memorization)
        {
            // Fase 3: Memorization (timer 10 detik, items terlihat penuh, tidak bisa interact)
            // Hanya untuk testing, langsung mulai memorization
            StartMemorization();
        }
        else if (startMode == StartMode.Game)
        {
            // Fase 4: Game (timer 60 detik, items transparan, bisa interact)
            // Hanya untuk testing, langsung mulai game
            StartGamePhaseDirectly();
        }
    }

    void Update()
    {
        if (isMemorizationPhase)
        {
            // Fase menghapal
            memorizationTimer -= Time.deltaTime;

            if (memorizationTimer <= 0)
            {
                memorizationTimer = 0;
                StartGamePhase(); // Mulai fase game setelah menghapal
            }

            UpdateMemorizationDisplay();
        }
        else if (isGameActive)
        {
            // Fase game
            currentTime -= Time.deltaTime;

            if (currentTime <= 0)
            {
                currentTime = 0;
                EndGame();
            }

            UpdateTimerDisplay();
        }
    }

    // Fase 3: MEMORIZATION PHASE (10 detik timer, items terlihat, tidak bisa interact)
    // Dipanggil dari: EndCutscene → StartInstruction → OnInstructionStartClicked → StartMemorization()
    // atau langsung dari Start() jika startMode == Memorization
    public void StartMemorization()
    {
        // Mulai dengan fase menghapal
        isMemorizationPhase = true;
        isGameActive = false;
        memorizationTimer = memorizationTime;
        totalScore = 0;
        correctClicks = 0;
        wrongClicks = 0;
        foundBarangSalah = 0;

        Debug.Log("========== MEMORIZATION PHASE STARTED (10 detik) ==========");
        Debug.Log($"isMemorizationPhase: {isMemorizationPhase}, isGameActive: {isGameActive}");
        Debug.Log($"memorizationTimer: {memorizationTimer}");

        // Hitung total BarangSalah di scene
        CountBarangSalah();

        // Sembunyikan panel end game dan instruction
        if (gameEndPanel != null)
            gameEndPanel.SetActive(false);
        if (instructionPanel != null)
            instructionPanel.SetActive(false);

        // Tampilkan timer display
        if (timerDisplay != null)
        {
            timerDisplay.gameObject.SetActive(true);
            // Set initial display
            timerDisplay.text = "Hapal: " + Mathf.CeilToInt(memorizationTimer).ToString();
        }

        // Set semua item terlihat untuk fase menghapal
        SetAllItemsVisible(true);
        // Ulangi sekali lagi di frame berikutnya untuk memastikan semua object yang baru aktif ikut terlihat
        StartCoroutine(EnsureMemorizationVisibilityNextFrame());
    }

    // Method untuk mulai fase game setelah menghapal (AUTO - setelah memorization 10 detik selesai)
    void StartGamePhase()
    {
        isMemorizationPhase = false;
        isGameActive = true;
        currentTime = gameTime;

        // Set semua item menjadi transparan
        SetAllItemsVisible(false);

        Debug.Log("========== GAME PHASE STARTED (60 detik) ==========");
        Debug.Log($"isMemorizationPhase: {isMemorizationPhase}, isGameActive: {isGameActive}");
        Debug.Log("Fase menghapal selesai! Game dimulai!");
    }

    // Untuk testing: langsung mulai game phase tanpa memorization
    void StartGamePhaseDirectly()
    {
        isMemorizationPhase = false;
        isGameActive = true;
        currentTime = gameTime;
        totalScore = 0;
        correctClicks = 0;
        wrongClicks = 0;
        foundBarangSalah = 0;

        CountBarangSalah();

        // Sembunyikan panel lain
        if (gameEndPanel != null) gameEndPanel.SetActive(false);
        if (instructionPanel != null) instructionPanel.SetActive(false);
        if (cutscenePanel != null) cutscenePanel.SetActive(false);

        // Tampilkan timer display
        if (timerDisplay != null)
        {
            timerDisplay.gameObject.SetActive(true);
            timerDisplay.text = string.Format("{0:00}:{1:00}", 1, 0);
        }

        // Set semua item menjadi transparan
        SetAllItemsVisible(false);

        Debug.Log("========== GAME PHASE STARTED DIRECTLY (FOR TESTING - 60 detik) ==========");
        Debug.Log($"isMemorizationPhase: {isMemorizationPhase}, isGameActive: {isGameActive}");
    }

    // Method untuk set visibility semua item
    void SetAllItemsVisible(bool visible)
    {
        StudyDeskObject[] allObjects = FindObjectsByType<StudyDeskObject>(FindObjectsSortMode.None);
        Debug.Log($"[VISIBILITY] Found {allObjects.Length} StudyDeskObject items");

        foreach (StudyDeskObject obj in allObjects)
        {
            if (visible)
            {
                // Set item terlihat penuh (untuk menghapal)
                obj.SetVisibilityForMemorization(true);
            }
            else
            {
                // Set item transparan (untuk game)
                obj.SetVisibilityForMemorization(false);
            }
        }
    }

    // Method untuk update display saat fase menghapal
    void UpdateMemorizationDisplay()
    {
        if (timerDisplay != null)
        {
            if (memorizationFontSize > 0)
            {
                timerDisplay.fontSize = memorizationFontSize;
            }
            int seconds = Mathf.CeilToInt(memorizationTimer);
            timerDisplay.text = "Hapal: " + seconds.ToString();
        }
    }

    // Pastikan semua item terlihat di frame berikutnya (mengatasi urutan Start antara GameManager dan item)
    IEnumerator EnsureMemorizationVisibilityNextFrame()
    {
        yield return null; // tunggu 1 frame
        if (isMemorizationPhase)
        {
            SetAllItemsVisible(true);
        }
    }

    // Method untuk register item BarangSalah
    public void RegisterBarangSalah()
    {
        totalBarangSalah++;
    }

    // Method untuk menghitung total BarangSalah di scene
    void CountBarangSalah()
    {
        totalBarangSalah = 0;
        StudyDeskObject[] allObjects = FindObjectsByType<StudyDeskObject>(FindObjectsSortMode.None);
        Debug.Log($"[COUNT] Checking {allObjects.Length} items for BarangSalah");

        foreach (StudyDeskObject obj in allObjects)
        {
            if (obj.jenisBarang == StudyDeskObject.ObjectType.BarangSalah)
            {
                totalBarangSalah++;
                Debug.Log($"[COUNTED] {obj.gameObject.name} - BarangSalah (TARGET)");
            }
            else
            {
                Debug.Log($"[COUNTED] {obj.gameObject.name} - BarangBenar (DECOY)");
            }
        }
        Debug.Log($"[TOTAL] {totalBarangSalah} BarangSalah items found");
    }

    public void UpdateScore(int amount, bool isCorrectItem)
    {
        // Jangan update score saat fase menghapal atau game belum aktif
        if (isMemorizationPhase || !isGameActive)
        {
            Debug.Log($"[SCORE UPDATE BLOCKED] Phase: Memorization={isMemorizationPhase}, GameActive={isGameActive}");
            return;
        }

        // Tambah score
        totalScore += amount;

        // Mencegah skor minus
        if (totalScore < 0)
            totalScore = 0;

        Debug.Log($"[SCORE UPDATE] Amount: {amount} | Total: {totalScore}");

        if (isCorrectItem)
        {
            correctClicks++;
            foundBarangSalah++;

            Debug.Log($"[CORRECT ITEM] Found: {foundBarangSalah}/{totalBarangSalah}");
        }
        else
        {
            wrongClicks++;
            Debug.Log($"[WRONG CLICK] Wrong clicks: {wrongClicks}");
        }
    }

    void UpdateTimerDisplay()
    {
        if (timerDisplay != null)
        {
            if (gameFontSize > 0)
            {
                timerDisplay.fontSize = gameFontSize;
            }
            int minutes = Mathf.FloorToInt(currentTime / 60);
            int seconds = Mathf.FloorToInt(currentTime % 60);
            timerDisplay.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    void EndGame()
    {
        isGameActive = false;

        // Hitung item yang belum ditemukan
        int missedItems = totalBarangSalah - foundBarangSalah;

        Debug.Log($"[ENDGAME DEBUG] totalScore = {totalScore}");
        Debug.Log($"[ENDGAME DEBUG] gameEndPanel is {(gameEndPanel != null ? "NOT NULL" : "NULL")}");
        Debug.Log($"[ENDGAME DEBUG] finalScoreText is {(finalScoreText != null ? "NOT NULL" : "NULL")}");

        // Sembunyikan timer display saat end game
        if (timerDisplay != null)
            timerDisplay.gameObject.SetActive(false);

        // Tampilkan hasil akhir panel
        if (gameEndPanel != null)
        {
            gameEndPanel.SetActive(true);
            Debug.Log($"[ENDGAME DEBUG] gameEndPanel activated");
        }
        
        // Pastikan settings panel tersembunyi saat EndGame muncul
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
        else
        {
            Debug.Log($"[ENDGAME ERROR] gameEndPanel is NULL! Cannot show end game panel");
        }

        // Isi final score
        if (finalScoreText != null)
        {
            finalScoreText.text = totalScore.ToString();
            Debug.Log($"[ENDGAME DEBUG] finalScoreText.text set to: {finalScoreText.text}");
        }
        else
        {
            Debug.Log($"[ENDGAME ERROR] finalScoreText is NULL! Cannot display score");
        }

        // Simpan high score untuk level ini (Level 1)
        string scoreKey = "HighScore_Level1";
        int currentHighScore = PlayerPrefs.GetInt(scoreKey, 0);
        if (totalScore > currentHighScore)
        {
            PlayerPrefs.SetInt(scoreKey, totalScore);
        }

        // Simpan total score Level 1
        PlayerPrefs.SetInt("TotalScore_Level1", totalScore);

        // Jika score >= 100, tandai level ini sebagai completed
        if (totalScore >= 100)
        {
            PlayerPrefs.SetInt("LastCompletedLevel", 1);
        }

        PlayerPrefs.Save();

        // Detailed end game logging
        Debug.Log("\n========== GAME OVER - LEVEL 1 SUMMARY ==========");
        Debug.Log($"Total Items to Find: {totalBarangSalah}");
        Debug.Log($"Items Found (Correct Clicks): {foundBarangSalah}");
        Debug.Log($"Wrong Items Clicked: {wrongClicks}");
        if (missedItems > 0)
        {
            Debug.Log($"Items Missed: {missedItems}");
        }
        Debug.Log($"Final Score: {totalScore}");
        Debug.Log($"High Score: {currentHighScore}");
        if (totalScore >= 100)
        {
            Debug.Log("✓ LEVEL PASSED (Score >= 100)");
        }
        else
        {
            Debug.Log("✗ LEVEL FAILED (Score < 100)");
        }
        Debug.Log("=============================================\n");
    }

    public bool IsGameActive()
    {
        return isGameActive;
    }

    public bool IsMemorizationPhase()
    {
        return isMemorizationPhase;
    }

    public int GetCurrentScore()
    {
        return totalScore;
    }

    // Method untuk retry level (restart level yang sama)
    public void RetryLevel()
    {
        // Reload scene yang sama
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Method untuk ke level berikutnya
    public void NextLevel()
    {
        // Simpan score ke PlayerPrefs untuk digunakan di level berikutnya
        PlayerPrefs.SetInt("TotalScore", totalScore);
        PlayerPrefs.Save();

        // Load scene level berikutnya
        if (!string.IsNullOrEmpty(nextLevelSceneName))
        {
            SceneManager.LoadScene(nextLevelSceneName);
        }
        else
        {
            Debug.LogWarning("Next Level Scene Name belum di-set!");
        }
    }

    // Method untuk setup button di Start
    void SetupButtons()
    {
        if (retryButton != null)
        {
            retryButton.onClick.AddListener(RetryLevel);
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.AddListener(NextLevel);
        }

        if (instructionStartButton != null)
        {
            instructionStartButton.onClick.RemoveAllListeners();
            instructionStartButton.onClick.AddListener(OnInstructionStartClicked);
        }

        if (cutsceneNextButton != null)
        {
            cutsceneNextButton.onClick.RemoveAllListeners();
            cutsceneNextButton.onClick.AddListener(OnCutsceneNextClicked);
            cutsceneNextButton.interactable = false;
        }

        if (cutsceneSkipButton != null)
        {
            cutsceneSkipButton.onClick.RemoveAllListeners();
            cutsceneSkipButton.onClick.AddListener(OnCutsceneSkipClicked);
        }
        
        // Settings Panel Buttons
        if (settingsButton != null)
        {
            settingsButton.onClick.RemoveAllListeners();
            settingsButton.onClick.AddListener(OnSettingsButtonClicked);
        }
        
        // Exit Button
        if (exitButton != null)
        {
            exitButton.onClick.RemoveAllListeners();
            exitButton.onClick.AddListener(OnExitClicked);
        }
    }

    void SetupUIReferences()
    {
        // Auto-find gameEndPanel if not assigned in Inspector
        if (gameEndPanel == null)
        {
            gameEndPanel = GameObject.Find("GameEndPanel");
            if (gameEndPanel != null)
            {
                Debug.Log("[SETUP] gameEndPanel auto-found: GameEndPanel");
            }
            else
            {
                // Try to find by name variation
                GameObject[] allPanels = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
                foreach (GameObject panel in allPanels)
                {
                    if (panel.name.Contains("EndPanel") || panel.name.Contains("end") || panel.name.Contains("End"))
                    {
                        gameEndPanel = panel;
                        Debug.Log($"[SETUP] gameEndPanel auto-found: {panel.name}");
                        break;
                    }
                }
            }
            if (gameEndPanel == null)
            {
                Debug.LogWarning("[SETUP ERROR] Could not auto-find gameEndPanel! Please assign it in Inspector");
            }
        }

        // Auto-find finalScoreText if not assigned in Inspector
        if (finalScoreText == null)
        {
            TextMeshProUGUI[] allTexts = FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None);
            foreach (TextMeshProUGUI text in allTexts)
            {
                if (text.name.Contains("Score") || text.name.Contains("score") || text.name.Contains("FinalScore"))
                {
                    finalScoreText = text;
                    Debug.Log($"[SETUP] finalScoreText auto-found: {text.name}");
                    break;
                }
            }
            if (finalScoreText == null)
            {
                Debug.LogWarning("[SETUP ERROR] Could not auto-find finalScoreText! Please assign it in Inspector");
            }
        }
    }

    // Dipanggil saat user klik Start di panel instruction
    // Dipanggil saat user klik "Start" di panel instruction
    // Transition: Instruction → Memorization
    public void OnInstructionStartClicked()
    {
        if (instructionPanel != null) instructionPanel.SetActive(false);
        StartMemorization();
    }

    // ========== CUTSCENE HANDLERS ==========
    // Fase 1: CUTSCENE PHASE (TIDAK ADA TIMER, TIDAK ADA INTERACTION)
    // Menampilkan dialog cerita dengan typing effect
    // Dipanggil dari: Start() jika startMode == Cutscene
    void StartCutscene()
    {
        // Sembunyikan panel lain yang tidak perlu
        if (instructionPanel != null) instructionPanel.SetActive(false);
        if (gameEndPanel != null) gameEndPanel.SetActive(false);
        if (timerDisplay != null) timerDisplay.gameObject.SetActive(false); // Timer tidak aktif saat cutscene

        // Tampilkan cutscene panel
        if (cutscenePanel != null) cutscenePanel.SetActive(true);

        // Prepare dialog
        currentDialogIndex = 0;
        if (cutsceneDialogText != null) cutsceneDialogText.text = "";
        if (cutsceneNextButton != null) cutsceneNextButton.interactable = false;

        // Make items fully visible during cutscene (optional, untuk konteks visual)
        SetAllItemsVisible(true);

        ShowCutsceneDialog(currentDialogIndex);

        Debug.Log("========== CUTSCENE PHASE (NO TIMER) ==========");
        Debug.Log("Showing cutscene dialogs...");
    }

    void ShowCutsceneDialog(int index)
    {
        if (cutsceneDialogText == null || index >= cutsceneDialogs.Length) return;

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        if (enableTypingEffect)
        {
            typingCoroutine = StartCoroutine(TypeText(cutsceneDialogs[index], index));
        }
        else
        {
            cutsceneDialogText.text = cutsceneDialogs[index];
            OnTypingComplete(index);
        }
    }

    IEnumerator TypeText(string fullText, int dialogIndex)
    {
        isTyping = true;
        cutsceneDialogText.text = "";
        foreach (char c in fullText.ToCharArray())
        {
            cutsceneDialogText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
        isTyping = false;
        OnTypingComplete(dialogIndex);
    }

    void OnTypingComplete(int dialogIndex)
    {
        if (cutsceneNextButton != null)
        {
            cutsceneNextButton.interactable = true;
            TextMeshProUGUI btnText = cutsceneNextButton.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null)
            {
                btnText.text = (dialogIndex >= cutsceneDialogs.Length - 1) ? "Lanjut" : "Next";
            }
        }
    }

    public void OnCutsceneNextClicked()
    {
        if (isTyping) return;
        currentDialogIndex++;
        if (currentDialogIndex < cutsceneDialogs.Length)
        {
            ShowCutsceneDialog(currentDialogIndex);
        }
        else
        {
            EndCutscene();
        }
    }

    public void OnCutsceneSkipClicked()
    {
        EndCutscene();
    }

    // Tampilkan panel Instruction dan siapkan fase menghapal
    // Fase 2: INSTRUCTION PHASE (TIDAK ADA TIMER)
    // Pemain melihat items yang tersedia, membaca instruksi, dan siap bermain
    // Dipanggil dari: EndCutscene → StartInstruction
    // atau langsung dari Start() jika startMode == Instruction (untuk testing)
    void StartInstruction()
    {
        // Pastikan cutscene dan endgame panel tidak tampil
        if (cutscenePanel != null) cutscenePanel.SetActive(false);
        if (gameEndPanel != null) gameEndPanel.SetActive(false);
        if (timerDisplay != null) timerDisplay.gameObject.SetActive(false);

        // Tampilkan panel instruction
        if (instructionPanel != null)
            instructionPanel.SetActive(true);

        // Set text instruksi
        if (instructionText != null)
            instructionText.text = "Cari barang yang tidak sesuai di meja belajar";

        // Pastikan semua item terlihat agar pemain bisa melihat posisi
        SetAllItemsVisible(true);

        // Pastikan visibility dipastikan di frame berikutnya
        StartCoroutine(EnsureMemorizationVisibilityNextFrame());

        Debug.Log("========== INSTRUCTION PHASE (NO TIMER) ==========");
        Debug.Log("Waiting for user to click START button...");
    }

    void EndCutscene()
    {
        if (cutscenePanel != null) cutscenePanel.SetActive(false);
        StartInstruction();
    }
    
    // Settings Panel Methods
    void OnSettingsButtonClicked()
    {
        Debug.Log("[Level 1] Settings button clicked!");
        
        if (settingsPanel == null)
        {
            Debug.LogError("[Level 1] Settings Panel is NULL! Please assign it in Inspector.");
            return;
        }
        
        // JANGAN sembunyikan gameEndPanel jika settingsPanel adalah child-nya
        // Hanya sembunyikan child GameEndPanel yang tidak diperlukan
        // Atau pastikan settingsPanel berada di luar gameEndPanel
        
        // Aktifkan settings panel
        settingsPanel.SetActive(true);
        Debug.Log($"[Level 1] Settings panel activated. Active: {settingsPanel.activeSelf}, ActiveInHierarchy: {settingsPanel.activeInHierarchy}");
        
        // Sembunyikan gameEndPanel hanya jika settingsPanel BUKAN child-nya
        if (gameEndPanel != null && !settingsPanel.transform.IsChildOf(gameEndPanel.transform))
        {
            gameEndPanel.SetActive(false);
            Debug.Log("[Level 1] Game End Panel hidden");
        }
        else if (gameEndPanel != null)
        {
            Debug.LogWarning("[Level 1] Settings Panel is a child of Game End Panel! Please move it outside.");
            // Sembunyikan child GameEndPanel yang lain, tapi biarkan settingsPanel aktif
            foreach (Transform child in gameEndPanel.transform)
            {
                if (child.gameObject != settingsPanel)
                {
                    child.gameObject.SetActive(false);
                }
            }
        }
        
        Debug.Log("[Level 1] Settings panel opened successfully");
    }
    
    void OnExitClicked()
    {
        Debug.Log("[Level 1] Exit button clicked - Returning to Main Menu");
        
        // Load Main Menu scene (Welcome)
        SceneManager.LoadScene("Welcome");
    }
}

