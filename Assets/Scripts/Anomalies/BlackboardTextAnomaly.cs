using UnityEngine;
using TMPro;

/// <summary>
/// Anomali 13: Tulisan papan tulis berubah menjadi "H-1 UTBK".
/// Auto-detect TextMeshPro jika dikosongkan.
/// </summary>
public class BlackboardTextAnomaly : BaseAnomaly
{
    [Header("Mode 1: TextMeshPro / Text Change (Rekomendasi)")]
    [Tooltip("Komponen TextMeshPro papan tulis. Jika dikosongkan, akan otomatis dicari di GameObject ini.")]
    [SerializeField] private TMP_Text blackboardTMPText;

    [Tooltip("Teks anomali yang akan muncul (default 'H-1 UTBK').")]
    [SerializeField] private string anomalyText = "H-1 UTBK";
    private string originalText;

    [Header("Mode 2: GameObject Swap (Opsional)")]
    [Tooltip("GameObject teks papan tulis normal.")]
    [SerializeField] private GameObject normalBlackboardTextObject;

    [Tooltip("GameObject teks papan tulis anomali ('H-1 UTBK').")]
    [SerializeField] private GameObject anomalyBlackboardTextObject;

    private void Awake()
    {
        // Auto find TMP_Text jika dikosongkan
        if (blackboardTMPText == null)
        {
            blackboardTMPText = GetComponent<TMP_Text>();
            if (blackboardTMPText == null) blackboardTMPText = GetComponentInChildren<TMP_Text>();
        }

        if (blackboardTMPText != null)
        {
            originalText = blackboardTMPText.text;
        }

        if (anomalyBlackboardTextObject != null)
        {
            anomalyBlackboardTextObject.SetActive(false);
        }
    }

    public override void EnableAnomaly()
    {
        IsActive = true;

        // Mode 1: Ubah teks TextMeshPro
        if (blackboardTMPText == null)
        {
            blackboardTMPText = GetComponent<TMP_Text>();
            if (blackboardTMPText == null) blackboardTMPText = GetComponentInChildren<TMP_Text>();
        }

        if (blackboardTMPText != null)
        {
            if (string.IsNullOrEmpty(originalText)) originalText = blackboardTMPText.text;
            
            blackboardTMPText.text = anomalyText;
            blackboardTMPText.enabled = true;
            blackboardTMPText.gameObject.SetActive(true);

            Debug.Log($"[BlackboardTextAnomaly] ✏️ Teks papan tulis diubah menjadi: '{anomalyText}'");
        }

        // Mode 2: Swap GameObject
        if (normalBlackboardTextObject != null) normalBlackboardTextObject.SetActive(false);
        if (anomalyBlackboardTextObject != null) anomalyBlackboardTextObject.SetActive(true);
    }

    public override void ResetAnomaly()
    {
        IsActive = false;

        if (blackboardTMPText != null)
        {
            blackboardTMPText.text = originalText;
            blackboardTMPText.enabled = true;
            blackboardTMPText.gameObject.SetActive(true);
        }

        if (normalBlackboardTextObject != null) normalBlackboardTextObject.SetActive(true);
        if (anomalyBlackboardTextObject != null) anomalyBlackboardTextObject.SetActive(false);
    }
}
