using UnityEngine;

/// <summary>
/// Sampel Anomali 1: Tembok tiba-tiba muncul teks "DON'T LEAVE".
/// Mewarisi BaseAnomaly (SOLID - Liskov Substitution Principle).
/// </summary>
public class WallTextAnomaly : BaseAnomaly
{
    [Header("Wall Text Target")]
    [Tooltip("GameObject teks di tembok (misal TextMesh / Decal / Canvas / Mesh Text). Jika dikosongkan (None), otomatis menggunakan GameObject ini sendiri.")]
    [SerializeField] private GameObject wallTextObject;

    private void Awake()
    {
        // Auto-assign ke gameObject sendiri jika field dikosongkan (None)
        if (wallTextObject == null)
        {
            wallTextObject = gameObject;
        }

        // Pastikan tersembunyi secara default saat game dimulai
        if (wallTextObject != null)
        {
            wallTextObject.SetActive(false);
        }
    }

    /// <summary>
    /// Mengaktifkan objek tulisan "DON'T LEAVE" di tembok.
    /// </summary>
    public override void EnableAnomaly()
    {
        IsActive = true;
        if (wallTextObject == null) wallTextObject = gameObject;
        
        wallTextObject.SetActive(true);
        Debug.Log($"[WallTextAnomaly] 👁️ Tulisan '{wallTextObject.name}' MUNCUL di tembok!");
    }

    /// <summary>
    /// Menyembunyikan kembali tulisan di tembok sehingga kondisi tembok menjadi Normal.
    /// </summary>
    public override void ResetAnomaly()
    {
        IsActive = false;
        if (wallTextObject == null) wallTextObject = gameObject;

        wallTextObject.SetActive(false);
    }
}
