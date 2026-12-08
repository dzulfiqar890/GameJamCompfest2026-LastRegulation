using UnityEngine;
using TMPro;

/// <summary>
/// Komponen untuk interaksi dengan Papan Informasi / Papan Peraturan (papan news).
/// Menampilkan UI full-screen hitam berisi informasi peraturan dan menghentikan pergerakan player.
/// </summary>
public class NewsBoardController : MonoBehaviour, IInteractable
{
    [Header("UI References")]
    [Tooltip("Panel UI full-screen hitam yang akan diaktifkan/nonaktifkan.")]
    [SerializeField] private GameObject uiPanel;

    [Tooltip("Komponen teks untuk menampilkan peraturan (opsional, jika ingin teks dinamis dari RuleManager).")]
    [SerializeField] private TMP_Text rulesText;

    [Tooltip("Teks petunjuk keluar (misal: 'Tekan E untuk keluar').")]
    [SerializeField] private TMP_Text exitPromptText;

    [Header("Player Reference")]
    [Tooltip("Reference ke PlayerMovement untuk menonaktifkan pergerakan.")]
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Options")]
    [Tooltip("Jika true, isi teks akan mengambil otomatis dari aturan aktif saat ini di RuleManager.")]
    [SerializeField] private bool useDynamicRuleText = true;

    [Tooltip("Teks statis jika useDynamicRuleText bernilai false.")]
    [TextArea(5, 10)]
    [SerializeField] private string staticInfoText = "PERATURAN SEKOLAH:\n\nIkuti arah petunjuk jam dinding.\nJangan abaikan keanehan.";

    private bool isReading = false;
    private float openTime = 0f;

    private void Start()
    {
        // Pastikan UI dalam keadaan mati saat mulai
        if (uiPanel != null)
        {
            uiPanel.SetActive(false);
        }

        // Auto-find player jika belum diassign
        if (playerMovement == null)
        {
            playerMovement = FindObjectOfType<PlayerMovement>();
        }

        // Setup exit prompt text default jika kosong
        if (exitPromptText != null)
        {
            exitPromptText.text = "[ Tekan E untuk keluar ]";
        }
    }

    private void Update()
    {
        if (isReading)
        {
            // Cegah langsung tertutup di frame yang sama saat menekan E untuk interaksi
            if (Time.time > openTime + 0.15f && Input.GetKeyDown(KeyCode.E))
            {
                CloseBoard();
            }
        }
    }

    /// <summary>
    /// Dipanggil saat player menekan E ke arah papan informasi.
    /// </summary>
    public void Interact()
    {
        if (isReading) return;

        OpenBoard();
    }

    private void OpenBoard()
    {
        isReading = true;
        openTime = Time.time;

        if (uiPanel != null)
        {
            uiPanel.SetActive(true);
        }

        // Tampilkan teks info/peraturan
        if (rulesText != null)
        {
            if (useDynamicRuleText && RuleManager.Instance != null)
            {
                rulesText.text = RuleManager.Instance.GetCurrentRuleText();
            }
            else
            {
                rulesText.text = staticInfoText;
            }
        }

        // Nonaktifkan gerakan player
        if (playerMovement != null)
        {
            playerMovement.EnableMovement(false);
            Debug.Log("[NewsBoardController] 📖 Player sedang membaca papan info. Gerakan dinonaktifkan.");
        }
    }

    private void CloseBoard()
    {
        isReading = false;

        if (uiPanel != null)
        {
            uiPanel.SetActive(false);
        }

        // Aktifkan kembali gerakan player
        if (playerMovement != null)
        {
            playerMovement.EnableMovement(true);
            Debug.Log("[NewsBoardController] 🚪 Player selesai membaca. Gerakan diaktifkan kembali.");
        }
    }
}
