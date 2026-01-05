using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class ChapterCutscene : MonoBehaviour
{
    [Header("Chapter Info")]
    public int chapterNumber = 1; // Chapter number (1, 2, 3, 4)
    
    [Header("UI Elements")]
    public GameObject cutscenePanel;
    public TextMeshProUGUI dialogText;
    public Button nextButton;
    public Button skipButton;
    
    [Header("Cutscene Settings")]
    [TextArea(3, 5)]
    public string[] dialogs = new string[] {
        "Chapter dialog 1",
        "Chapter dialog 2",
        "Chapter dialog 3"
    };
    
    public float typingSpeed = 0.05f;
    public bool enableTypingEffect = true;
    
    [Header("Level Scenes")]
    public string[] levelScenes = { "Level 1", "Level 2", "Level 3", "Level 4", "Level 5", "Level 6", "Level 7", "Level 8" };
    public int[] levelsPerChapter = { 2, 2, 2, 2 }; // Level 1-2 = Chapter 1, Level 3-4 = Chapter 2, dst.
    
    private int currentDialogIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;
    
    void Start()
    {
        SetupButtons();
        
        // Tandai bahwa cutscene ini sudah dilihat
        MarkCutsceneAsSeen();
        
        // Tampilkan cutscene panel
        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(true);
        }
        
        // Mulai dialog pertama
        ShowNextDialog();
    }
    
    void SetupButtons()
    {
        if (nextButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(OnNextClicked);
        }
        
        if (skipButton != null)
        {
            skipButton.onClick.RemoveAllListeners();
            skipButton.onClick.AddListener(OnSkipClicked);
        }
    }
    
    void MarkCutsceneAsSeen()
    {
        // Simpan flag bahwa cutscene ini sudah dilihat
        string cutsceneKey = "HasSeenChapter" + chapterNumber + "Cutscene";
        PlayerPrefs.SetInt(cutsceneKey, 1);
        PlayerPrefs.Save();
        
        Debug.Log($"[Chapter {chapterNumber} Cutscene] Marked as seen");
    }
    
    void ShowNextDialog()
    {
        if (currentDialogIndex >= dialogs.Length)
        {
            // Semua dialog selesai, lanjut ke level pertama di chapter ini
            EndCutscene();
            return;
        }
        
        // Stop typing coroutine jika masih berjalan
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        
        string dialog = dialogs[currentDialogIndex];
        
        if (enableTypingEffect)
        {
            // Mulai typing effect
            typingCoroutine = StartCoroutine(TypeDialog(dialog));
        }
        else
        {
            // Langsung tampilkan teks tanpa typing effect
            if (dialogText != null)
            {
                dialogText.text = dialog;
            }
            isTyping = false;
        }
        
        currentDialogIndex++;
    }
    
    IEnumerator TypeDialog(string text)
    {
        isTyping = true;
        if (dialogText != null)
        {
            dialogText.text = "";
        }
        
        foreach (char c in text)
        {
            if (dialogText != null)
            {
                dialogText.text += c;
            }
            yield return new WaitForSeconds(typingSpeed);
        }
        
        isTyping = false;
    }
    
    void OnNextClicked()
    {
        if (isTyping)
        {
            // Jika masih typing, langsung tampilkan seluruh teks
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }
            
            if (currentDialogIndex > 0 && currentDialogIndex <= dialogs.Length)
            {
                if (dialogText != null)
                {
                    dialogText.text = dialogs[currentDialogIndex - 1];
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
    
    void OnSkipClicked()
    {
        Debug.Log($"[Chapter {chapterNumber} Cutscene] Skipped");
        
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        
        EndCutscene();
    }
    
    void EndCutscene()
    {
        // Cari level pertama di chapter ini
        int firstLevelInChapter = GetFirstLevelInChapter(chapterNumber);
        
        if (firstLevelInChapter > 0 && firstLevelInChapter <= levelScenes.Length)
        {
            string levelSceneName = levelScenes[firstLevelInChapter - 1];
            Debug.Log($"[Chapter {chapterNumber} Cutscene] Ended, loading Level {firstLevelInChapter} ({levelSceneName})");
            
            SceneManager.LoadScene(levelSceneName);
        }
        else
        {
            Debug.LogWarning($"[Chapter {chapterNumber} Cutscene] Level pertama di chapter ini tidak ditemukan!");
        }
    }
    
    // Method untuk mendapatkan level pertama di chapter
    int GetFirstLevelInChapter(int chapterNum)
    {
        int startLevel = 1;
        for (int i = 0; i < chapterNum - 1; i++)
        {
            if (i < levelsPerChapter.Length)
                startLevel += levelsPerChapter[i];
        }
        return startLevel;
    }
}

