using UnityEngine;

/// <summary>
/// Mengelola waktu game dalam range 09:00 - 16:00.
/// Waktu direpresentasikan sebagai int jam (9, 10, 11, 12, 13, 14, 15, 16).
/// Setiap keputusan BENAR → jam bertambah 1 jam.
/// Jika keputusan SALAH → jam di-reset ke 09:00.
/// </summary>
public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    [Header("Time Settings")]
    [Tooltip("Jam awal game (default 9 = pukul 09:00).")]
    [SerializeField] private int startHour = 9;

    [Tooltip("Jam akhir yang memicu Ending (default 16 = pukul 16:00).")]
    [SerializeField] private int endHour = 16;

    public int CurrentHour { get; private set; }

    /// <summary>Event dilempar saat jam berubah. Parameter: jam baru.</summary>
    public static event System.Action<int> OnHourChanged;

    /// <summary>Event dilempar saat jam mencapai 16:00 (trigger ending).</summary>
    public static event System.Action OnEndingTimeReached;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        ResetTime();
    }

    /// <summary>Menambah 1 jam (dipanggil saat keputusan BENAR).</summary>
    public void AdvanceHour()
    {
        if (CurrentHour >= endHour) return;

        CurrentHour++;
        Debug.Log($"[TimeManager] ⏰ Jam Maju → Sekarang: {CurrentHour:D2}:00");
        OnHourChanged?.Invoke(CurrentHour);

        if (CurrentHour >= endHour)
        {
            Debug.Log("[TimeManager] 🏁 Jam 16:00 Tercapai → Ending dipicu!");
            OnEndingTimeReached?.Invoke();
        }
    }

    /// <summary>Reset jam ke 09:00 (dipanggil saat keputusan SALAH).</summary>
    public void ResetTime()
    {
        CurrentHour = startHour;
        Debug.Log($"[TimeManager] 🔄 Jam di-reset ke {CurrentHour:D2}:00");
        OnHourChanged?.Invoke(CurrentHour);
    }

    public bool HasReachedEndTime() => CurrentHour >= endHour;
}
