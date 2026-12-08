using UnityEngine;

/// <summary>
/// Interface modular untuk komponen yang ingin mendengarkan event transisi loop (seperti Clock, Anomaly Manager, Rule Manager, dll).
/// </summary>
public interface ILoopEventListener
{
    /// <summary>
    /// Dipanggil sebelum teleportasi player dilakukan.
    /// Tempat yang tepat untuk Rule Manager menentukan apakah loop berhasil atau reset.
    /// </summary>
    void OnPreLoopTransition(int currentLoopIndex);

    /// <summary>
    /// Dipanggil setelah teleportasi player selesai dilakukan.
    /// Tempat yang tepat untuk Anomaly Manager melakukan spawn/despawn atau Clock meng-update angka loop.
    /// </summary>
    void OnPostLoopTransition(int newLoopIndex);
}
