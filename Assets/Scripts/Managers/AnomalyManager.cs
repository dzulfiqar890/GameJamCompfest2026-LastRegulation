using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manager pusat pengelola Anomaly System.
/// Mendengarkan event transisi dari LoopManager melalui ILoopEventListener.
/// Menerapkan probabilitas 65% Anomaly / 35% Normal dan menjamin hanya 1 anomali aktif per loop.
/// </summary>
public class AnomalyManager : MonoBehaviour, ILoopEventListener
{
    public static AnomalyManager Instance { get; private set; }

    [Header("Anomaly Probability Setup")]
    [Range(0f, 100f)]
    [Tooltip("Persentase kemunculan Anomali dalam loop. Default = 65%. Set 100% untuk tes selalu Anomali, atau 0% untuk tes selalu Normal.")]
    [SerializeField] private float anomalyChance = 65f;

    [Header("Registered Anomalies")]
    [Tooltip("Daftar seluruh Anomali yang terdaftar di game. Cukup tambahkan script anomali baru ke list ini di Inspector.")]
    [SerializeField] private List<BaseAnomaly> availableAnomalies = new List<BaseAnomaly>();

    [Header("Debug & Status")]
    [SerializeField] private bool verboseLogging = true;

    /// <summary>
    /// Anomali yang sedang aktif di loop saat ini. Null jika loop dalam keadaan Normal.
    /// </summary>
    public BaseAnomaly CurrentActiveAnomaly { get; private set; }

    /// <summary>
    /// Mengembalikan true jika loop saat ini memiliki anomali.
    /// </summary>
    public bool HasActiveAnomaly => CurrentActiveAnomaly != null && CurrentActiveAnomaly.IsActive;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // Pastikan semua anomali di awal dalam keadaan ter-reset (Normal)
        ResetAllAnomalies();
    }

    /// <summary>
    /// Dipanggil dari LoopManager SEBELUM player diteleportasi.
    /// Mematikan/Mereset anomali sebelumnya.
    /// </summary>
    public void OnPreLoopTransition(int currentLoopIndex)
    {
        if (verboseLogging)
        {
            Debug.Log("[AnomalyManager] 🔄 Pre-Transition: Mereset semua status anomali...");
        }

        ResetAllAnomalies();
    }

    /// <summary>
    /// Dipanggil dari LoopManager SETELAH player diteleportasi ke awal koridor.
    /// Menentukan secara acak apakah loop ini Normal atau ada 1 Anomali.
    /// </summary>
    public void OnPostLoopTransition(int newLoopIndex)
    {
        // 1. Reset ulang untuk memastikan kebersihan state
        ResetAllAnomalies();

        // 2. Jika daftar anomali kosong, paksa ke loop normal
        if (availableAnomalies == null || availableAnomalies.Count == 0)
        {
            Debug.LogWarning("[AnomalyManager] ⚠️ Tidak ada Anomali yang terdaftar di 'availableAnomalies'! Loop akan berjalan NORMAL.");
            CurrentActiveAnomaly = null;
            return;
        }

        // 3. Roll probabilitas (0% - 100%)
        float roll = Random.Range(0f, 100f);

        if (roll <= anomalyChance)
        {
            // --- KONDISI ANOMALY (65%) ---
            int randomIndex = Random.Range(0, availableAnomalies.Count);
            CurrentActiveAnomaly = availableAnomalies[randomIndex];

            if (CurrentActiveAnomaly != null)
            {
                CurrentActiveAnomaly.EnableAnomaly();

                if (verboseLogging)
                {
                    Debug.Log($"[AnomalyManager] 👻 ROLL: {roll:F1}% (<= {anomalyChance}%) -> ANOMALY AKTIF! [{CurrentActiveAnomaly.AnomalyName}]");
                }
            }
        }
        else
        {
            // --- KONDISI NORMAL (35%) ---
            CurrentActiveAnomaly = null;

            if (verboseLogging)
            {
                Debug.Log($"[AnomalyManager] 🟩 ROLL: {roll:F1}% (> {anomalyChance}%) -> LOOP NORMAL (Tanpa Anomali).");
            }
        }
    }

    /// <summary>
    /// Mereset seluruh anomali yang terdaftar ke posisi/keadaan default (Normal).
    /// </summary>
    public void ResetAllAnomalies()
    {
        CurrentActiveAnomaly = null;

        if (availableAnomalies == null) return;

        foreach (BaseAnomaly anomaly in availableAnomalies)
        {
            if (anomaly != null)
            {
                anomaly.ResetAnomaly();
            }
        }
    }

    /// <summary>
    /// Mendaftarkan anomali baru secara runtime jika diperlukan.
    /// </summary>
    public void RegisterAnomaly(BaseAnomaly anomaly)
    {
        if (anomaly != null && !availableAnomalies.Contains(anomaly))
        {
            availableAnomalies.Add(anomaly);
        }
    }

    // --- CONTEXT MENU UNTUK DEBUG & PENGUJIANCEPAT DI UNITY EDITOR ---

    [ContextMenu("DEBUG: Force Trigger Anomaly")]
    public void DebugForceTriggerAnomaly()
    {
        ResetAllAnomalies();
        if (availableAnomalies.Count > 0)
        {
            CurrentActiveAnomaly = availableAnomalies[Random.Range(0, availableAnomalies.Count)];
            CurrentActiveAnomaly.EnableAnomaly();
            Debug.Log($"[AnomalyManager DEBUG] Paksa Mengaktifkan Anomali: {CurrentActiveAnomaly.AnomalyName}");
        }
    }

    [ContextMenu("DEBUG: Force Reset (Normal State)")]
    public void DebugForceReset()
    {
        ResetAllAnomalies();
        Debug.Log("[AnomalyManager DEBUG] Paksa Kembali ke Kondisi NORMAL.");
    }
}
