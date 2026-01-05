using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ToyRoomObject : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    // Enum untuk jenis barang
    public enum ObjectType { BarangBenar, BarangSalah }

    [SerializeField]
    private ObjectType _jenisBarang = ObjectType.BarangBenar;

    public ObjectType jenisBarang
    {
        get { return _jenisBarang; }
        set { _jenisBarang = value; }
    }

    [Header("Visual Settings")]
    public float normalAlpha = 0.3f;  // Alpha saat game phase (item transparan)
    public float hoverAlpha = 1f;    // Alpha saat hover (item jelas)
    public float hoverScale = 1.1f;  // Scale saat hover
    public float hoverBrightness = 1.3f; // Kecerahan saat hover

    private CanvasGroup canvasGroup;
    private Vector3 originalScale;
    private Color originalColor;
    private bool canInteract = false;
    private bool isHovering = false;

    void Awake()
    {
        // Pastikan ada RectTransform (PENTING untuk UI)
        RectTransform rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
        {
            rectTransform = gameObject.AddComponent<RectTransform>();
            Debug.LogWarning($"[ToyRoomObject] RectTransform ditambahkan ke {gameObject.name}");
        }

        // Pastikan ada Image component (PENTING untuk raycast detection)
        Image image = GetComponent<Image>();
        if (image == null)
        {
            image = gameObject.AddComponent<Image>();
            Debug.LogWarning($"[ToyRoomObject] Image component ditambahkan ke {gameObject.name}");
        }
        
        // PENTING: Pastikan raycastTarget enabled agar pointer events bekerja
        image.raycastTarget = true;

        // Get CanvasGroup (untuk alpha control)
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        
        // PENTING: Pastikan CanvasGroup tidak memblokir raycast
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;

        // Simpan original scale dan color
        originalScale = transform.localScale;
        originalColor = image.color;

        // Jika BarangSalah, register ke GameManager
        if (jenisBarang == ObjectType.BarangSalah)
        {
            if (GameManagerLevel3.instance != null)
            {
                GameManagerLevel3.instance.RegisterToyRoomObjectSalah();
            }
        }
    }

    void Start()
    {
        // Pastikan Image component ada dan raycastTarget enabled
        Image image = GetComponent<Image>();
        if (image != null)
        {
            image.raycastTarget = true;
            
            // Pastikan originalColor sudah disimpan
            if (originalColor.a == 0 && image.color.a > 0)
            {
                originalColor = image.color;
            }
        }

        // Pastikan CanvasGroup setup benar
        if (canvasGroup != null)
        {
            // Saat Start, cek fase game saat ini
            if (GameManagerLevel3.instance != null)
            {
                if (GameManagerLevel3.instance.IsMemorizationPhase())
                {
                    // Saat memorization: tidak bisa interact
                    canvasGroup.blocksRaycasts = false;
                    canInteract = false;
                }
                else if (GameManagerLevel3.instance.IsGameActive())
                {
                    // Saat game: bisa interact
                    canvasGroup.blocksRaycasts = true;
                    canInteract = true;
                }
            }
        }
    }

    // Method untuk set visibility
    // isMemorizing = true (saat instruction/memorization)
    // isMemorizing = false (saat game, transparan)
    public void SetVisibilityForMemorization(bool isMemorizing)
    {
        if (isMemorizing)
        {
            // Saat memorization: item terlihat penuh, tidak bisa interact
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = false; // Tidak bisa di-click saat memorization
            canInteract = false;
        }
        else
        {
            // Saat game: item transparan, bisa interact
            canvasGroup.alpha = normalAlpha;
            canvasGroup.blocksRaycasts = true; // Bisa di-click saat game
            canInteract = true;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Hanya bisa interact saat game phase
        if (!canInteract || !GameManagerLevel3.instance.IsGameActive())
        {
            return;
        }

        // Cek jenis barang
        if (jenisBarang == ObjectType.BarangSalah)
        {
            // Barang salah (harus diklik) = benar
            Debug.Log("Benar! Kamu menemukan mainan yang salah tempat: " + gameObject.name);
            GameManagerLevel3.instance.UpdateScore(10, true);

            // Disable object ini setelah diklik
            gameObject.SetActive(false);
        }
        else
        {
            // Barang benar (tidak harus diklik) = salah
            Debug.Log("Salah! Ini adalah mainan yang seharusnya di sini: " + gameObject.name);
            GameManagerLevel3.instance.UpdateScore(-20, false);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Hanya hover effect saat game active
        if (!canInteract || !GameManagerLevel3.instance.IsGameActive())
        {
            return;
        }

        isHovering = true;

        // Terapkan hover visual
        canvasGroup.alpha = hoverAlpha;
        transform.localScale = originalScale * hoverScale;

        // Apply brightness (opsional, menggunakan color)
        Image image = GetComponent<Image>();
        if (image != null)
        {
            Color hoverColor = originalColor;
            hoverColor.r = Mathf.Min(hoverColor.r * hoverBrightness, 1f);
            hoverColor.g = Mathf.Min(hoverColor.g * hoverBrightness, 1f);
            hoverColor.b = Mathf.Min(hoverColor.b * hoverBrightness, 1f);
            image.color = hoverColor;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isHovering)
        {
            return;
        }

        isHovering = false;

        // Reset visual ke state game
        canvasGroup.alpha = normalAlpha;
        transform.localScale = originalScale;

        // Reset color
        Image image = GetComponent<Image>();
        if (image != null)
        {
            image.color = originalColor;
        }
    }
}
