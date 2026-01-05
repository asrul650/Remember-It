using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManagerLevel3 : MonoBehaviour
{
    public static GameManagerLevel3 instance;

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
        "Ruang mainan ini... penuh dengan kenangan indah",
        "Tapi ada mainan yang tidak seharusnya di sini...",
        "Aku harus menemukannya sebelum terlambat"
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
    public string nextLevelSceneName = "Level 4"; // Nama scene level berikutnya
    
    [Header("Settings Panel (EndGame)")]
    public GameObject settingsPanel; // Panel untuk settings di EndGame
    public Button exitButton; // Tombol untuk exit game

    [Header("Item Tracking")]
    private int totalScore = 0; // Total score (tidak ditampilkan di Inspector)
    private int totalToyRoomObjectSalah = 0; // Total item ToyRoomObject yang salah di scene
    private int foundToyRoomObjectSalah = 0; // Item ToyRoomObject salah yang sudah ditemukan
    private int correctClicks = 0; // Item yang tidak sesuai (benar diklik)
    private int wrongClicks = 0; // Item yang sesuai (salah diklik)

    [Header("Scoring")]
    public int bonusCompleteScore = 100; // Bonus jika semua item ditemukan
    public int penaltyPerMissedItem = 10; // Penalty per item yang belum ditemukan

    [Header("Achievement - Chapter 2")]
    public GameObject achievementPanel; // Panel untuk menampilkan achievement chapter
    public GameObject achievementNotification; // Notification popup (kanan atas dengan animasi)
    public Button achievementNotificationButton; // Button untuk buka detail achievement
    public Button achievementCloseButton; // Button untuk tutup achievement panel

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
            // Fase 2: Instruction (pemain melihat items yang tersedia)
            // Tidak ada timer, tidak ada item interaction
            StartInstruction();
        }
        else if (startMode == StartMode.Memorization)
        {
            // Fase 3: Memorization (timer 10 detik, items terlihat penuh, tidak bisa interact)
            // Hanya untuk testing, langsung mulai memorization
            StartGame();
        }
        else if (startMode == StartMode.Game)
        {
            // Fase 4: Game (timer 60 detik, items transparan, bisa interact)
            // Hanya untuk testing, langsung mulai game
            // Mulai langsung fase game (melewatkan memorization)
            isMemorizationPhase = false;
            isGameActive = true;
            currentTime = gameTime;
            SetAllItemsVisible(false);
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

    // Fase 1: CUTSCENE PHASE
    // Menampilkan dialog cerita dengan typing effect (opsional)
    public void StartCutscene()
    {
        // Reset dialog
        currentDialogIndex = 0;
        isTyping = false;

        Debug.Log("========== CUTSCENE PHASE STARTED ==========");

        // Sembunyikan panel lain
        if (instructionPanel != null) instructionPanel.SetActive(false);
        if (gameEndPanel != null) gameEndPanel.SetActive(false);
        if (timerDisplay != null) timerDisplay.gameObject.SetActive(false);

        // Tampilkan cutscene panel
        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(true);
        }

        // Tampilkan dialog pertama
        ShowNextDialog();
    }

    void ShowNextDialog()
    {
        if (currentDialogIndex >= cutsceneDialogs.Length)
        {
            // Semua dialog selesai, lanjut ke instruction
            EndCutscene();
            return;
        }

        // Stop typing coroutine jika masih berjalan
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        string dialogText = cutsceneDialogs[currentDialogIndex];

        if (enableTypingEffect)
        {
            // Mulai typing effect
            typingCoroutine = StartCoroutine(TypeDialog(dialogText));
        }
        else
        {
            // Langsung tampilkan teks tanpa typing effect
            if (cutsceneDialogText != null)
            {
                cutsceneDialogText.text = dialogText;
            }
            isTyping = false;
        }

        currentDialogIndex++;
    }

    IEnumerator TypeDialog(string text)
    {
        isTyping = true;
        if (cutsceneDialogText != null)
        {
            cutsceneDialogText.text = "";
        }

        foreach (char c in text)
        {
            if (cutsceneDialogText != null)
            {
                cutsceneDialogText.text += c;
            }
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    void EndCutscene()
    {
        Debug.Log("========== CUTSCENE ENDED, MOVING TO INSTRUCTION ==========");

        if (cutscenePanel != null)
            cutscenePanel.SetActive(false);

        StartInstruction();
    }

    public void OnCutsceneNextClicked()
    {
        if (isTyping)
        {
            // Jika masih typing, langsung tampilkan seluruh teks
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }

            if (currentDialogIndex > 0 && currentDialogIndex <= cutsceneDialogs.Length)
            {
                if (cutsceneDialogText != null)
                {
                    cutsceneDialogText.text = cutsceneDialogs[currentDialogIndex - 1];
                }
            }
            isTyping = false;
        }
        else
        {
            // Lanjut ke dialog berikutnya
            ShowNextDialog();
        }
    }

    public void OnCutsceneSkipClicked()
    {
        Debug.Log("========== CUTSCENE SKIPPED ==========");

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        if (cutscenePanel != null)
            cutscenePanel.SetActive(false);

        StartInstruction();
    }

    // Fase 2: INSTRUCTION PHASE
    void StartInstruction()
    {
        // Sembunyikan cutscene panel
        if (cutscenePanel != null) cutscenePanel.SetActive(false);

        // Tampilkan instruction panel dan tunggu klik
        if (instructionPanel != null)
        {
            instructionPanel.SetActive(true);
        }
        if (instructionText != null)
        {
            instructionText.text = "Cari mainan yang tidak sesuai di ruang mainan";
        }

        // Semua item visible saat instruction
        SetAllItemsVisible(true);

        Debug.Log("========== INSTRUCTION PHASE (NO TIMER) ==========");
    }

    // Dipanggil saat user klik Start di panel instruction
    // Transition: Instruction → Memorization
    public void OnInstructionStartClicked()
    {
        if (instructionPanel != null) instructionPanel.SetActive(false);
        StartGame();
    }

    // Fase 3: MEMORIZATION PHASE
    public void StartGame()
    {
        // Mulai dengan fase menghapal
        isMemorizationPhase = true;
        isGameActive = false;
        memorizationTimer = memorizationTime;
        totalScore = 0;
        correctClicks = 0;
        wrongClicks = 0;
        foundToyRoomObjectSalah = 0;

        // Hitung total ToyRoomObject salah di scene
        CountToyRoomObjectSalah();

        // Sembunyikan panel end game
        if (gameEndPanel != null)
            gameEndPanel.SetActive(false);

        // Tampilkan timer display
        if (timerDisplay != null)
            timerDisplay.gameObject.SetActive(true);

        // Set semua item terlihat untuk fase menghapal
        SetAllItemsVisible(true);
        // Ulangi sekali lagi di frame berikutnya untuk memastikan semua object yang baru aktif ikut terlihat
        StartCoroutine(EnsureMemorizationVisibilityNextFrame());
    }

    // Method untuk mulai fase game setelah menghapal
    void StartGamePhase()
    {
        isMemorizationPhase = false;
        isGameActive = true;
        currentTime = gameTime;

        // Set semua item menjadi transparan
        SetAllItemsVisible(false);

        Debug.Log("========== GAME PHASE STARTED (60 detik) ==========");
        Debug.Log("Fase menghapal selesai! Game dimulai!");
    }

    // Method untuk set visibility semua item
    void SetAllItemsVisible(bool visible)
    {
        ToyRoomObject[] allObjects = FindObjectsByType<ToyRoomObject>(FindObjectsSortMode.None);
        foreach (ToyRoomObject obj in allObjects)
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

    // Method untuk register item ToyRoomObject salah
    public void RegisterToyRoomObjectSalah()
    {
        totalToyRoomObjectSalah++;
    }

    // Method untuk menghitung total ToyRoomObject salah di scene
    void CountToyRoomObjectSalah()
    {
        totalToyRoomObjectSalah = 0;
        ToyRoomObject[] allObjects = FindObjectsByType<ToyRoomObject>(FindObjectsSortMode.None);
        foreach (ToyRoomObject obj in allObjects)
        {
            if (obj.jenisBarang == ToyRoomObject.ObjectType.BarangSalah)
            {
                totalToyRoomObjectSalah++;
            }
        }
    }

    public void UpdateScore(int amount, bool isCorrectItem)
    {
        // Jangan update score saat fase menghapal
        if (isMemorizationPhase || !isGameActive) return;

        totalScore += amount;

        // Mencegah skor minus jika kamu mau
        if (totalScore < 0) totalScore = 0;

        Debug.Log($"[SCORE UPDATE] Amount: {amount} | Total: {totalScore}");

        if (isCorrectItem)
        {
            correctClicks++;
            foundToyRoomObjectSalah++;

            Debug.Log($"[CORRECT ITEM] Found: {foundToyRoomObjectSalah}/{totalToyRoomObjectSalah}");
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

        // Hitung item yang belum ditemukan (tidak mengurangi skor)
        int missedItems = totalToyRoomObjectSalah - foundToyRoomObjectSalah;

        // Sembunyikan timer display saat end game
        if (timerDisplay != null)
            timerDisplay.gameObject.SetActive(false);

        // Tampilkan hasil akhir panel
        if (gameEndPanel != null)
        {
            gameEndPanel.SetActive(true);
        }
        
        // Pastikan settings panel tersembunyi saat EndGame muncul
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        // Isi final score
        if (finalScoreText != null)
            finalScoreText.text = totalScore.ToString();

        // Simpan high score untuk level ini (Level 3)
        string scoreKey = "HighScore_Level3";
        int currentHighScore = PlayerPrefs.GetInt(scoreKey, 0);
        if (totalScore > currentHighScore)
        {
            PlayerPrefs.SetInt(scoreKey, totalScore);
        }

        // Simpan total score Level 3
        PlayerPrefs.SetInt("TotalScore_Level3", totalScore);

        // Jika score >= 100, tandai level ini sebagai completed
        if (totalScore >= 100)
        {
            int lastCompleted = PlayerPrefs.GetInt("LastCompletedLevel", 0);
            if (3 > lastCompleted)
            {
                PlayerPrefs.SetInt("LastCompletedLevel", 3);
            }
        }

        // CHAPTER 2 ACHIEVEMENT SYSTEM
        // Hitung total score dari Level 3 + Level 4
        int level4Score = PlayerPrefs.GetInt("TotalScore_Level4", 0);
        int chapterTotalScore = totalScore + level4Score;
        bool chapterAchievementUnlocked = chapterTotalScore >= 200;

        if (chapterAchievementUnlocked)
        {
            Debug.Log($"[CHAPTER 2 ACHIEVEMENT] UNLOCKED! Chapter Total Score: {chapterTotalScore} (Level 3: {totalScore} + Level 4: {level4Score})");
            // Tampilkan notification dengan animasi
            ShowAchievementNotification();
        }
        else
        {
            Debug.Log($"[CHAPTER 2 ACHIEVEMENT] NOT UNLOCKED. Chapter Total: {chapterTotalScore} (need 200)");
            if (achievementPanel != null)
            {
                achievementPanel.SetActive(false);
            }
            if (achievementNotification != null)
            {
                achievementNotification.SetActive(false);
            }
        }

        PlayerPrefs.Save();

        Debug.Log("Game Selesai! Skor Akhir: " + totalScore);
        Debug.Log("Item Benar Ditemukan: " + foundToyRoomObjectSalah + "/" + totalToyRoomObjectSalah);
        Debug.Log("Item Salah Diklik: " + wrongClicks);
        if (missedItems > 0)
        {
            Debug.Log("Item Terlewat: " + missedItems);
        }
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
        }

        if (cutsceneSkipButton != null)
        {
            cutsceneSkipButton.onClick.RemoveAllListeners();
            cutsceneSkipButton.onClick.AddListener(OnCutsceneSkipClicked);
        }

        if (achievementNotificationButton != null)
        {
            achievementNotificationButton.onClick.RemoveAllListeners();
            achievementNotificationButton.onClick.AddListener(OnAchievementNotificationClicked);
        }

        if (achievementCloseButton != null)
        {
            achievementCloseButton.onClick.RemoveAllListeners();
            achievementCloseButton.onClick.AddListener(OnAchievementCloseClicked);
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

    // Achievement methods
    void ShowAchievementNotification()
    {
        if (achievementNotification != null)
        {
            // Tampilkan notification dengan animasi
            achievementNotification.SetActive(true);
            
            // Trigger animasi (slide in dari kanan)
            CanvasGroup canvasGroup = achievementNotification.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = achievementNotification.AddComponent<CanvasGroup>();
            }
            canvasGroup.alpha = 0;
            
            // Animate notification dengan coroutine
            StartCoroutine(AnimateNotificationSlideIn(achievementNotification, canvasGroup));
        }
    }

    IEnumerator AnimateNotificationSlideIn(GameObject notification, CanvasGroup canvasGroup)
    {
        float duration = 0.5f; // Durasi animasi
        float elapsedTime = 0f;

        RectTransform rectTransform = notification.GetComponent<RectTransform>();
        Vector2 startPos = rectTransform.anchoredPosition;
        Vector2 endPos = startPos;
        endPos.x = startPos.x - 50; // Slide from right

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            // Smooth slide in
            rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            // Fade in
            canvasGroup.alpha = Mathf.Lerp(0, 1, t);

            yield return null;
        }

        rectTransform.anchoredPosition = endPos;
        canvasGroup.alpha = 1;
    }

    public void OnAchievementNotificationClicked()
    {
        // Buka achievement detail panel
        if (achievementPanel != null)
        {
            achievementPanel.SetActive(true);

            // Animate panel masuk
            CanvasGroup panelCanvasGroup = achievementPanel.GetComponent<CanvasGroup>();
            if (panelCanvasGroup == null)
            {
                panelCanvasGroup = achievementPanel.AddComponent<CanvasGroup>();
            }
            panelCanvasGroup.alpha = 0;

            StartCoroutine(AnimateAchievementPanelFadeIn(achievementPanel, panelCanvasGroup));
        }
    }

    IEnumerator AnimateAchievementPanelFadeIn(GameObject panel, CanvasGroup canvasGroup)
    {
        float duration = 0.5f;
        float elapsedTime = 0f;

        RectTransform rectTransform = panel.GetComponent<RectTransform>();
        Vector3 startScale = Vector3.one * 0.8f;
        Vector3 endScale = Vector3.one;

        rectTransform.localScale = startScale;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            // Scale in
            rectTransform.localScale = Vector3.Lerp(startScale, endScale, t);
            // Fade in
            canvasGroup.alpha = Mathf.Lerp(0, 1, t);

            yield return null;
        }

        rectTransform.localScale = endScale;
        canvasGroup.alpha = 1;
    }

    public void OnAchievementCloseClicked()
    {
        // Close achievement panel dengan animasi
        if (achievementPanel != null)
        {
            StartCoroutine(AnimateAchievementPanelFadeOut());
        }
    }

    IEnumerator AnimateAchievementPanelFadeOut()
    {
        float duration = 0.3f;
        float elapsedTime = 0f;

        RectTransform rectTransform = achievementPanel.GetComponent<RectTransform>();
        CanvasGroup canvasGroup = achievementPanel.GetComponent<CanvasGroup>();

        Vector3 startScale = rectTransform.localScale;
        Vector3 endScale = Vector3.one * 0.8f;
        float startAlpha = canvasGroup.alpha;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            // Scale out
            rectTransform.localScale = Vector3.Lerp(startScale, endScale, t);
            // Fade out
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0, t);

            yield return null;
        }

        achievementPanel.SetActive(false);
        rectTransform.localScale = startScale;
        canvasGroup.alpha = startAlpha;
    }
    
    // Settings Panel Methods
    void OnSettingsButtonClicked()
    {
        Debug.Log("[Level 3] Settings button clicked!");
        
        if (settingsPanel == null)
        {
            Debug.LogError("[Level 3] Settings Panel is NULL! Please assign it in Inspector.");
            return;
        }
        
        // Aktifkan settings panel
        settingsPanel.SetActive(true);
        Debug.Log($"[Level 3] Settings panel activated. Active: {settingsPanel.activeSelf}, ActiveInHierarchy: {settingsPanel.activeInHierarchy}");
        
        // Sembunyikan gameEndPanel hanya jika settingsPanel BUKAN child-nya
        if (gameEndPanel != null && !settingsPanel.transform.IsChildOf(gameEndPanel.transform))
        {
            gameEndPanel.SetActive(false);
            Debug.Log("[Level 3] Game End Panel hidden");
        }
        else if (gameEndPanel != null)
        {
            Debug.LogWarning("[Level 3] Settings Panel is a child of Game End Panel! Please move it outside.");
            // Sembunyikan child GameEndPanel yang lain, tapi biarkan settingsPanel aktif
            foreach (Transform child in gameEndPanel.transform)
            {
                if (child.gameObject != settingsPanel)
                {
                    child.gameObject.SetActive(false);
                }
            }
        }
        
        Debug.Log("[Level 3] Settings panel opened successfully");
    }
    
    void OnExitClicked()
    {
        Debug.Log("[Level 3] Exit button clicked - Returning to Main Menu");
        
        // Load Main Menu scene (Welcome)
        SceneManager.LoadScene("Welcome");
    }
}
