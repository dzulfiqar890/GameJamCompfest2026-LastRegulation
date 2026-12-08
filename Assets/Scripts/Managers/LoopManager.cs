using UnityEngine;

public class LoopManager : MonoBehaviour
{
    public static LoopManager Instance { get; private set; }

    [Header("Teleportation References")]
    [Tooltip("Transform Player yang akan diteleportasi.")]
    [SerializeField] private Transform playerTransform;

    [Tooltip("Point/Lokasi tempat player akan ditransfer kembali di awal koridor.")]
    [SerializeField] private Transform spawnPoint;

    [Header("Loop State")]
    [Tooltip("Indeks loop saat ini (misal: 0 = Loop 0 / Exit 8 counter).")]
    [SerializeField] private int currentLoopIndex = 0;

    [Tooltip("Jika true, loop akan bertambah 1 secara otomatis setiap transisi pintu dipicu. " +
             "Dapat dimatikan nanti saat Rule Manager sudah aktif menentukan sukses/gagal loop.")]
    [SerializeField] private bool autoIncrementLoop = true;

    // C# Events untuk integrasi modular tanpa tight coupling
    public static event System.Action<int> OnPreLoopTransition;
    public static event System.Action<int> OnPostLoopTransition;
    public static event System.Action<int> OnLoopIndexChanged;

    public int CurrentLoopIndex => currentLoopIndex;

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
        // Auto-find player jika belum diassign di Inspector
        if (playerTransform == null)
        {
            PlayerMovement movement = FindObjectOfType<PlayerMovement>();
            if (movement != null)
            {
                playerTransform = movement.transform;
            }
            else
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null) playerTransform = playerObj.transform;
            }
        }

        if (playerTransform == null)
        {
            Debug.LogError("[LoopManager] Player Transform BELUM DI-ASSIGN di Inspector dan tidak ditemukan di scene!");
        }

        if (spawnPoint == null)
        {
            Debug.LogWarning("[LoopManager] Spawn Point BELUM DI-ASSIGN di Inspector! Pastikan membuat GameObject kosong sebagai titik acuan spawn.");
        }
    }

    /// <summary>
    /// Memulai proses transisi looping (pintu dibuka).
    /// </summary>
    public void TriggerLoopTransition()
    {
        if (playerTransform == null || spawnPoint == null)
        {
            Debug.LogError("[LoopManager] Gagal melakukan transisi! PlayerTransform atau SpawnPoint belum diassign!");
            return;
        }

        Debug.Log($"[LoopManager] 🔁 Menjalankan Transisi Loop (Loop Awal: {currentLoopIndex})");

        // 1. Notifikasi Pre-Transition (Untuk Rule Manager / Anomaly Manager di masa depan)
        OnPreLoopTransition?.Invoke(currentLoopIndex);
        NotifyPreLoopListeners();

        // 2. Eksekusi Teleportasi Player ke Spawn Point
        PerformTeleport();

        // 3. Evaluasi Loop (Bawaan: auto increment jika dipasang true)
        if (autoIncrementLoop)
        {
            currentLoopIndex++;
            Debug.Log($"[LoopManager] 📈 Auto-Increment Loop -> Loop Saat Ini: {currentLoopIndex}");
            OnLoopIndexChanged?.Invoke(currentLoopIndex);
        }

        // 4. Notifikasi Post-Transition (Untuk Spawning Anomaly / Updating Clock di masa depan)
        OnPostLoopTransition?.Invoke(currentLoopIndex);
        NotifyPostLoopListeners();
    }

    /// <summary>
    /// Teleportasi instan player tanpa animasi pintu / scene reload.
    /// Mematikan CharacterController sementara agar posisi dapat diubah tanpa dikunci fisik Unity.
    /// </summary>
    private void PerformTeleport()
    {
        CharacterController controller = playerTransform.GetComponent<CharacterController>();

        if (controller != null)
        {
            controller.enabled = false; // Nonaktifkan controller agar posisi aman diset
        }

        // Ubah Posisi & Rotasi ke Spawn Point
        playerTransform.position = spawnPoint.position;
        playerTransform.rotation = spawnPoint.rotation;

        if (controller != null)
        {
            controller.enabled = true; // Aktifkan kembali controller
        }

        Debug.Log($"[LoopManager] ⚡ Player berhasil diteleportasi ke Spawn Point: {spawnPoint.position}");
    }

    /// <summary>
    /// Menambah hitungan loop secara eksplisit (misal dipanggil oleh Rule Manager saat tebakan benar).
    /// </summary>
    public void AdvanceLoop()
    {
        currentLoopIndex++;
        Debug.Log($"[LoopManager] Loop advanced to: {currentLoopIndex}");
        OnLoopIndexChanged?.Invoke(currentLoopIndex);
    }

    /// <summary>
    /// Mereset hitungan loop ke 0 (misal dipanggil oleh Rule Manager saat tebakan salah).
    /// </summary>
    public void ResetLoop()
    {
        currentLoopIndex = 0;
        Debug.Log("[LoopManager] Loop reset to 0!");
        OnLoopIndexChanged?.Invoke(currentLoopIndex);
    }

    /// <summary>
    /// Mengeset angka loop ke nilai spesifik.
    /// </summary>
    public void SetLoopIndex(int index)
    {
        currentLoopIndex = index;
        Debug.Log($"[LoopManager] Loop index set to: {currentLoopIndex}");
        OnLoopIndexChanged?.Invoke(currentLoopIndex);
    }

    // Helper notification untuk MonoBehaviour yang mengimplementasikan ILoopEventListener
    private void NotifyPreLoopListeners()
    {
        MonoBehaviour[] allScripts = FindObjectsOfType<MonoBehaviour>();
        foreach (MonoBehaviour script in allScripts)
        {
            if (script is ILoopEventListener listener)
            {
                listener.OnPreLoopTransition(currentLoopIndex);
            }
        }
    }

    private void NotifyPostLoopListeners()
    {
        MonoBehaviour[] allScripts = FindObjectsOfType<MonoBehaviour>();
        foreach (MonoBehaviour script in allScripts)
        {
            if (script is ILoopEventListener listener)
            {
                listener.OnPostLoopTransition(currentLoopIndex);
            }
        }
    }
}
