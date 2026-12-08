using UnityEngine;

/// <summary>
/// Abstract Base Class untuk semua Anomaly di game (SOLID - Open/Closed Principle).
/// Setiap anomali baru cukup mewarisi class ini dan mengimplementasikan EnableAnomaly() dan ResetAnomaly().
/// </summary>
public abstract class BaseAnomaly : MonoBehaviour
{
    [Header("Anomaly Info")]
    [Tooltip("ID unik anomali untuk tracking atau debugging.")]
    [SerializeField] private string anomalyId;

    [Tooltip("Nama/Deskripsi singkat anomali.")]
    [SerializeField] private string anomalyName;

    public string AnomalyId => string.IsNullOrEmpty(anomalyId) ? GetType().Name : anomalyId;
    public string AnomalyName => string.IsNullOrEmpty(anomalyName) ? GetType().Name : anomalyName;

    public bool IsActive { get; protected set; }

    /// <summary>
    /// Mengaktifkan visual/audio/behavior anomali pada loop ini.
    /// </summary>
    public abstract void EnableAnomaly();

    /// <summary>
    /// Mengembalikan objek ke keadaan semula / normal.
    /// </summary>
    public abstract void ResetAnomaly();
}
