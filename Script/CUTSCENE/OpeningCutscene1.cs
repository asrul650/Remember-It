using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class OpeningCutscene1 : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject cutscenePanel;
    public TextMeshProUGUI dialogText;
    public Button nextButton;
    public Button skipButton;
    
    [Header("Cutscene Settings")]
    [TextArea(3, 5)]
    public string[] dialogs = new string[] {
        "Nara sedang merasa sangat lelah setelah seharian kuliah...",
        "Banyak sekali tugas yang harus dikerjakan, membuatnya kesal.",
        "Nara memutuskan untuk mengerjakan tugas dan membuka laptopnya."
    };
    
    public float typingSpeed = 0.05f;
    public bool enableTypingEffect = true;
    
    [Header("Next Scene")]
    public string nextSceneName = "OpeningCutscene2"; // Scene setelah Opening Cutscene 1 selesai
    
    private int currentDialogIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;
    
    void Start()
    {
        SetupButtons();
        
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
    
    void ShowNextDialog()
    {
        if (currentDialogIndex >= dialogs.Length)
        {
            // Semua dialog selesai, lanjut ke Opening Cutscene 2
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
        Debug.Log("[Opening Cutscene 1] Skipped");
        
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        
        EndCutscene();
    }
    
    void EndCutscene()
    {
        Debug.Log("[Opening Cutscene 1] Ended, loading Opening Cutscene 2");
        
        // Load Opening Cutscene 2
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("[Opening Cutscene 1] Next Scene Name belum di-set!");
        }
    }
}

