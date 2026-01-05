using UnityEngine;
using System.Collections;

/// <summary>
/// Script untuk animasi transisi panel (fade in/out, slide)
/// </summary>
public class PanelTransition : MonoBehaviour
{
    [Header("Transition Settings")]
    public float fadeDuration = 0.3f;
    public bool slideFromRight = true;
    public float slideDistance = 100f;
    
    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private Vector3 originalPosition;
    
    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        
        rectTransform = GetComponent<RectTransform>();
        originalPosition = rectTransform.anchoredPosition;
    }
    
    /// <summary>
    /// Show panel dengan animasi fade in dan slide
    /// </summary>
    public void ShowPanel()
    {
        gameObject.SetActive(true);
        StartCoroutine(AnimateShow());
    }
    
    /// <summary>
    /// Hide panel dengan animasi fade out dan slide
    /// </summary>
    public void HidePanel()
    {
        StartCoroutine(AnimateHide());
    }
    
    IEnumerator AnimateShow()
    {
        // Set initial state
        canvasGroup.alpha = 0f;
        Vector3 startPos = originalPosition;
        if (slideFromRight)
        {
            startPos.x += slideDistance;
        }
        else
        {
            startPos.x -= slideDistance;
        }
        rectTransform.anchoredPosition = startPos;
        
        float elapsed = 0f;
        
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            
            // Smooth interpolation
            float smoothT = t * t * (3f - 2f * t); // Smoothstep
            
            canvasGroup.alpha = smoothT;
            rectTransform.anchoredPosition = Vector3.Lerp(startPos, originalPosition, smoothT);
            
            yield return null;
        }
        
        // Pastikan mencapai target
        canvasGroup.alpha = 1f;
        rectTransform.anchoredPosition = originalPosition;
    }
    
    IEnumerator AnimateHide()
    {
        float elapsed = 0f;
        Vector3 startPos = rectTransform.anchoredPosition;
        Vector3 endPos = originalPosition;
        
        if (slideFromRight)
        {
            endPos.x += slideDistance;
        }
        else
        {
            endPos.x -= slideDistance;
        }
        
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            
            // Smooth interpolation
            float smoothT = t * t * (3f - 2f * t); // Smoothstep
            
            canvasGroup.alpha = 1f - smoothT;
            rectTransform.anchoredPosition = Vector3.Lerp(startPos, endPos, smoothT);
            
            yield return null;
        }
        
        // Pastikan mencapai target
        canvasGroup.alpha = 0f;
        rectTransform.anchoredPosition = endPos;
        gameObject.SetActive(false);
    }
    
    /// <summary>
    /// Show panel tanpa animasi (instant)
    /// </summary>
    public void ShowPanelInstant()
    {
        gameObject.SetActive(true);
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
        }
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = originalPosition;
        }
    }
    
    /// <summary>
    /// Hide panel tanpa animasi (instant)
    /// </summary>
    public void HidePanelInstant()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }
        gameObject.SetActive(false);
    }
}

