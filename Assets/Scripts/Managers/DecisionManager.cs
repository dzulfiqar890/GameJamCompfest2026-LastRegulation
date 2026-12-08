using UnityEngine;

/// <summary>
/// Manager pusat yang menangkap keputusan player (MAJU / KEMBALI).
/// Mengirimkan event ke RuleManager untuk dievaluasi (benar/salah).
/// Tidak memiliki logika game rule sendiri → SRP terjaga.
/// </summary>
public class DecisionManager : MonoBehaviour
{
    public static DecisionManager Instance { get; private set; }

    /// <summary>
    /// Event dilempar saat player membuat keputusan (menyentuh pintu transisi).
    /// Parameter: PlayerDecision yang dipilih.
    /// </summary>
    public static event System.Action<PlayerDecision> OnDecisionMade;

    public PlayerDecision LastDecision { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Dipanggil oleh TransitionDoor saat player menekan E.
    /// </summary>
    public void SubmitDecision(PlayerDecision decision)
    {
        LastDecision = decision;

        string label = decision == PlayerDecision.Forward ? "MAJU ➡️" : "KEMBALI ⬅️";
        Debug.Log($"[DecisionManager] 🎯 Player memilih: {label}");

        OnDecisionMade?.Invoke(decision);
    }
}
