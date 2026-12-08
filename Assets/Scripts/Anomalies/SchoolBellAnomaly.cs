using UnityEngine;

/// <summary>
/// Anomali 8: Bel sekolah berbunyi.
/// Memainkan suara AudioSource bel sekolah HANYA saat anomali aktif, dan BERHENTI saat reset/loop berganti.
/// </summary>
public class SchoolBellAnomaly : BaseAnomaly
{
    [Header("Audio Setup")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip bellSound;

    [Tooltip("Jika true, bel sekolah akan terus berulang (loop). Jika false, diputar sekali saja saat enter loop.")]
    [SerializeField] private bool loopSound = true;

    private void Awake()
    {
        InitializeAudio();
    }

    private void InitializeAudio()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        // Matikan playOnAwake dan hentikan suara jika tidak sengaja aktif dari awal
        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            // Jangan biarkan audio source play on awake lewat setting komponen
            if (audioSource.isPlaying && !IsActive)
            {
                audioSource.Stop();
            }
        }
    }

    public override void EnableAnomaly()
    {
        IsActive = true;
        InitializeAudio();

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            if (bellSound != null) audioSource.clip = bellSound;

            audioSource.loop = loopSound;
            audioSource.Play();
            Debug.Log("[SchoolBellAnomaly] 🔔 Bel sekolah BERBUNYI!");
        }
        else
        {
            Debug.LogWarning("[SchoolBellAnomaly] AudioSource tidak ditemukan!");
        }
    }

    public override void ResetAnomaly()
    {
        IsActive = false;
        
        // Pastikan AudioSource ter-grab meskipun Awake() belum dipanggil Unity
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.Stop();
        }
    }
}
