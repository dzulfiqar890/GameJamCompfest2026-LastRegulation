using UnityEngine;
using TMPro;

/// <summary>
/// Anomali 4: Nomor kelas berubah (misal Class A jadi Class 666 atau objek plang kelas tertukar).
/// Supports TextMeshPro, UI Text, maupun GameObject swap.
/// </summary>
public class ClassNumberChangeAnomaly : BaseAnomaly
{
    [Header("Mode 1: TextMeshPro / Text Change")]
    [SerializeField] private TMP_Text classNumberTMPText;
    [SerializeField] private string anomalyText = "CLASS ???";
    private string originalText;

    [Header("Mode 2: GameObject Swap")]
    [SerializeField] private GameObject normalClassSign;
    [SerializeField] private GameObject anomalyClassSign;

    private void Awake()
    {
        if (classNumberTMPText != null)
        {
            originalText = classNumberTMPText.text;
        }
    }

    public override void EnableAnomaly()
    {
        IsActive = true;

        // Mode 1: Ubah teks
        if (classNumberTMPText != null)
        {
            if (string.IsNullOrEmpty(originalText)) originalText = classNumberTMPText.text;
            classNumberTMPText.text = anomalyText;
        }

        // Mode 2: Swap GameObject
        if (normalClassSign != null) normalClassSign.SetActive(false);
        if (anomalyClassSign != null) anomalyClassSign.SetActive(true);

        Debug.Log("[ClassNumberChangeAnomaly] 🚪 Nomor kelas berubah!");
    }

    public override void ResetAnomaly()
    {
        IsActive = false;

        if (classNumberTMPText != null)
        {
            classNumberTMPText.text = originalText;
        }

        if (normalClassSign != null) normalClassSign.SetActive(true);
        if (anomalyClassSign != null) anomalyClassSign.SetActive(false);
    }
}
