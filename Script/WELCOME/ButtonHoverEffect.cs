using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

/// <summary>
/// Script untuk menambahkan efek hover yang smooth pada button
/// </summary>
public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Hover Settings")]
    public float hoverScale = 1.1f; // Scale saat hover
    public float hoverBrightness = 1.2f; // Brightness multiplier saat hover
    public float transitionSpeed = 0.2f; // Kecepatan animasi
    
    [Header("Click Settings")]
    public float clickScale = 0.95f; // Scale saat diklik
    
    private Vector3 originalScale;
    private Color originalColor;
    private Image buttonImage;
    private TextMeshProUGUI buttonText;
    private bool isHovering = false;
    private bool isPressed = false;
    
    void Start()
    {
        // Simpan scale asli
        originalScale = transform.localScale;
        
        // Get Image component
        buttonImage = GetComponent<Image>();
        if (buttonImage != null)
        {
            originalColor = buttonImage.color;
        }
        
        // Get Text component (bisa di child atau di button sendiri)
        buttonText = GetComponentInChildren<TextMeshProUGUI>();
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
        StartCoroutine(AnimateHover(true));
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        isPressed = false;
        StartCoroutine(AnimateHover(false));
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        StartCoroutine(AnimateClick(true));
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        if (isHovering)
        {
            StartCoroutine(AnimateClick(false));
        }
    }
    
    IEnumerator AnimateHover(bool isEntering)
    {
        Vector3 targetScale = isEntering ? originalScale * hoverScale : originalScale;
        Color targetColor = originalColor;
        
        if (isEntering)
        {
            targetColor.r = Mathf.Clamp01(originalColor.r * hoverBrightness);
            targetColor.g = Mathf.Clamp01(originalColor.g * hoverBrightness);
            targetColor.b = Mathf.Clamp01(originalColor.b * hoverBrightness);
        }
        
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        Color startColor = buttonImage != null ? buttonImage.color : originalColor;
        
        while (elapsed < transitionSpeed)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / transitionSpeed;
            
            // Smooth interpolation
            float smoothT = t * t * (3f - 2f * t); // Smoothstep
            
            transform.localScale = Vector3.Lerp(startScale, targetScale, smoothT);
            
            if (buttonImage != null)
            {
                buttonImage.color = Color.Lerp(startColor, targetColor, smoothT);
            }
            
            if (buttonText != null && isEntering)
            {
                // Text juga sedikit lebih terang
                Color textColor = buttonText.color;
                textColor.a = Mathf.Lerp(textColor.a, 1f, smoothT);
                buttonText.color = textColor;
            }
            
            yield return null;
        }
        
        // Pastikan mencapai target
        transform.localScale = targetScale;
        if (buttonImage != null)
        {
            buttonImage.color = targetColor;
        }
    }
    
    IEnumerator AnimateClick(bool isPressing)
    {
        Vector3 targetScale = isPressing ? originalScale * clickScale : (isHovering ? originalScale * hoverScale : originalScale);
        
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        float duration = 0.1f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }
        
        transform.localScale = targetScale;
    }
}

