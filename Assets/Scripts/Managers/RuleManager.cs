using UnityEngine;

/// <summary>
/// RuleManager adalah inti evaluasi keputusan player berdasarkan jam aktif.
///
/// RULE GAME:
/// 09:00 - 11:00 → Normal = MAJU | Anomaly = KEMBALI
/// 12:00 - 14:00 → Anomaly = MAJU | Normal = KEMBALI
/// 15:00 - 16:00 → Aturan tidak bisa dipercaya (acak / trap)
///
/// Alur: DecisionManager.OnDecisionMade → RuleManager.Evaluate()
///        → Benar: TimeManager.AdvanceHour() + LoopManager.TriggerLoopTransition()
///        → Salah: WrongDecisionHandler (reset)
/// </summary>
public class RuleManager : MonoBehaviour
{
    public static RuleManager Instance { get; private set; }

    [Header("Phase 3 Chaos Settings (15:00 - 16:00)")]
    [Tooltip("Probabilitas aturan menjadi TERBALIK saat jam 15:00 (range 0-100). Default: 50%.")]
    [SerializeField] private float chaosFlipChance = 50f;

    /// <summary>Event dilempar saat evaluasi selesai. true = Benar, false = Salah.</summary>
    public static event System.Action<bool> OnDecisionEvaluated;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnEnable() => DecisionManager.OnDecisionMade += Evaluate;
    private void OnDisable() => DecisionManager.OnDecisionMade -= Evaluate;

    /// <summary>
    /// Evaluasi keputusan player berdasarkan jam saat ini dan status anomali.
    /// </summary>
    private void Evaluate(PlayerDecision decision)
    {
        if (TimeManager.Instance == null || AnomalyManager.Instance == null)
        {
            Debug.LogError("[RuleManager] TimeManager atau AnomalyManager tidak ditemukan!");
            return;
        }

        int currentHour = TimeManager.Instance.CurrentHour;
        bool hasAnomaly = AnomalyManager.Instance.HasActiveAnomaly;
        bool isCorrect = false;

        // --- FASE 1: 09:00 - 11:00 ---
        if (currentHour >= 9 && currentHour <= 11)
        {
            // Normal → MAJU (Forward), Anomaly → KEMBALI (TurnBack)
            isCorrect = hasAnomaly
                ? decision == PlayerDecision.TurnBack
                : decision == PlayerDecision.Forward;

            Debug.Log($"[RuleManager] 🕘 Fase 1 (09-11) | Anomali: {hasAnomaly} | Pilihan: {decision} | Benar: {isCorrect}");
        }
        // --- FASE 2: 12:00 - 14:00 ---
        else if (currentHour >= 12 && currentHour <= 14)
        {
            // Anomaly → MAJU (Forward), Normal → KEMBALI (TurnBack)
            isCorrect = hasAnomaly
                ? decision == PlayerDecision.Forward
                : decision == PlayerDecision.TurnBack;

            Debug.Log($"[RuleManager] 🕛 Fase 2 (12-14) | Anomali: {hasAnomaly} | Pilihan: {decision} | Benar: {isCorrect}");
        }
        // --- FASE 3: 15:00 - 16:00 (Chaos) ---
        else if (currentHour >= 15)
        {
            float roll = Random.Range(0f, 100f);
            bool ruleFlipped = roll < chaosFlipChance;

            if (!ruleFlipped)
            {
                // Masih gunakan aturan Fase 2
                isCorrect = hasAnomaly
                    ? decision == PlayerDecision.Forward
                    : decision == PlayerDecision.TurnBack;
            }
            else
            {
                // Aturan terbalik (Chaos)
                isCorrect = hasAnomaly
                    ? decision == PlayerDecision.TurnBack
                    : decision == PlayerDecision.Forward;
            }

            Debug.Log($"[RuleManager] 🕒 Fase 3 Chaos (15+) | Roll: {roll:F1}% | Terbalik: {ruleFlipped} | Benar: {isCorrect}");
        }

        // Lempar event hasil evaluasi
        OnDecisionEvaluated?.Invoke(isCorrect);

        if (isCorrect)
        {
            Debug.Log("[RuleManager] ✅ Keputusan BENAR → Jam Maju + Loop Berikutnya");
            TimeManager.Instance.AdvanceHour();

            // Hanya trigger loop biasa jika belum mencapai ending
            if (!TimeManager.Instance.HasReachedEndTime())
            {
                LoopManager.Instance?.TriggerLoopTransition();
            }
        }
        else
        {
            Debug.Log("[RuleManager] ❌ Keputusan SALAH → Trigger Wrong Decision");
            // WrongDecisionHandler akan mendengarkan OnDecisionEvaluated(false)
        }
    }

    /// <summary>
    /// Mengembalikan string aturan berdasarkan jam aktif (untuk ditampilkan di UI).
    /// </summary>
    public string GetCurrentRuleText()
    {
        if (TimeManager.Instance == null) return "";

        int hour = TimeManager.Instance.CurrentHour;

        if (hour >= 9 && hour <= 11)
            return "Anomali → KEMBALI\nNormal → MAJU";
        else if (hour >= 12 && hour <= 14)
            return "Anomali → MAJU\nNormal → KEMBALI";
        else
            return "???";
    }
}
