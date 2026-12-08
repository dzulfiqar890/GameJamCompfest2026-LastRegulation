using UnityEngine;

/// <summary>
/// Pintu transisi koridor (Exit 8 style).
/// Mengimplementasikan IInteractable sehingga dipanggil saat player menekan E.
/// Tidak punya animasi pintu. Langsung submit keputusan ke DecisionManager.
/// DecisionType menentukan apakah pintu ini = MAJU (Forward) atau KEMBALI (TurnBack).
/// </summary>
public class TransitionDoor : MonoBehaviour, IInteractable
{
    [Header("Door Type")]
    [Tooltip("Forward = Pintu di ujung DEPAN koridor (pilihan MAJU).\nTurnBack = Pintu di ujung BELAKANG koridor (pilihan KEMBALI).")]
    [SerializeField] private PlayerDecision decisionType = PlayerDecision.Forward;

    [Header("Door Status")]
    [Tooltip("Jika true, pintu terkunci dan tidak bisa dipicu.")]
    [SerializeField] private bool isLocked = false;

    [Header("Optional Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip doorSound;

    private void Awake()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    /// <summary>
    /// Dipanggil dari PlayerInteraction saat Raycast mengenai pintu ini dan player menekan E.
    /// </summary>
    public void Interact()
    {
        if (isLocked)
        {
            Debug.Log($"[TransitionDoor] Pintu {gameObject.name} TERKUNCI.");
            return;
        }

        Debug.Log($"[TransitionDoor] 🚪 Player menekan E pada: {gameObject.name} | Tipe: {decisionType}");

        if (audioSource != null && doorSound != null)
        {
            audioSource.PlayOneShot(doorSound);
        }

        // Submit keputusan ke DecisionManager → bukan ke LoopManager langsung
        // RuleManager yang akan menentukan apakah perlu trigger loop atau reset
        if (DecisionManager.Instance != null)
        {
            DecisionManager.Instance.SubmitDecision(decisionType);
        }
        else
        {
            Debug.LogError("[TransitionDoor] DecisionManager.Instance tidak ditemukan!");
        }
    }

    public void SetLocked(bool locked) => isLocked = locked;
    public PlayerDecision DecisionType => decisionType;
}
