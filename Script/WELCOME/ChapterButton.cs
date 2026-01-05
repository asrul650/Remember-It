using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Script khusus untuk Chapter Button dengan status locked/unlocked
/// </summary>
public class ChapterButton : MonoBehaviour
{
    [Header("Chapter Info")]
    public int chapterNumber = 1;
    public string chapterTitle = "";
    
    [Header("UI References")]
    public Image buttonImage;
    public TextMeshProUGUI chapterNumberText;
    public TextMeshProUGUI chapterTitleText;
    public TextMeshProUGUI statusText;
    public GameObject lockIcon; // Optional: icon untuk locked state
    
    [Header("Colors")]
    public Color unlockedColor = new Color(0.29f, 0.56f, 0.89f); // #4a90e2
    public Color lockedColor = new Color(0.23f, 0.23f, 0.23f); // #3a3a3a
    public Color unlockedTextColor = Color.white;
    public Color lockedTextColor = new Color(0.69f, 0.69f, 0.69f); // #b0b0b0
    
    private Button button;
    private bool isUnlocked = false;
    
    void Awake()
    {
        button = GetComponent<Button>();
        if (buttonImage == null)
            buttonImage = GetComponent<Image>();
    }
    
    /// <summary>
    /// Set status button (unlocked/locked)
    /// </summary>
    public void SetUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;
        
        if (button != null)
        {
            button.interactable = unlocked;
        }
        
        // Update visual
        if (buttonImage != null)
        {
            buttonImage.color = unlocked ? unlockedColor : lockedColor;
        }
        
        // Update text
        if (statusText != null)
        {
            statusText.text = unlocked ? "Unlocked" : "Locked";
            statusText.color = unlocked ? unlockedTextColor : lockedTextColor;
        }
        
        // Update chapter number text
        if (chapterNumberText != null)
        {
            chapterNumberText.color = unlocked ? unlockedTextColor : lockedTextColor;
        }
        
        // Update chapter title text
        if (chapterTitleText != null)
        {
            chapterTitleText.color = unlocked ? unlockedTextColor : lockedTextColor;
        }
        
        // Show/hide lock icon
        if (lockIcon != null)
        {
            lockIcon.SetActive(!unlocked);
        }
    }
    
    /// <summary>
    /// Set chapter info
    /// </summary>
    public void SetChapterInfo(int number, string title)
    {
        chapterNumber = number;
        chapterTitle = title;
        
        if (chapterNumberText != null)
        {
            chapterNumberText.text = "Chapter " + number;
        }
        
        if (chapterTitleText != null && !string.IsNullOrEmpty(title))
        {
            chapterTitleText.text = title;
        }
    }
    
    public bool IsUnlocked()
    {
        return isUnlocked;
    }
}

