using UnityEngine;

/// <summary>
/// Anomali 11: Sosok hitam muncul di Class B.
/// Mengaktifkan GameObject sosok hitam pada Class B saat anomali aktif.
/// </summary>
public class BlackFigureAnomaly : BaseAnomaly
{
    [Header("Black Figure Target")]
    [Tooltip("GameObject Sosok Hitam yang berdiri/muncul di Class B.")]
    [SerializeField] private GameObject blackFigureObject;

    private void Awake()
    {
        if (blackFigureObject != null)
        {
            blackFigureObject.SetActive(false);
        }
    }

    public override void EnableAnomaly()
    {
        IsActive = true;

        if (blackFigureObject != null)
        {
            blackFigureObject.SetActive(true);
            Debug.Log($"[BlackFigureAnomaly] 🕴️ Sosok Hitam MUNCUL di Class B ({blackFigureObject.name})!");
        }
        else
        {
            Debug.LogWarning("[BlackFigureAnomaly] blackFigureObject belum di-assign di Inspector!");
        }
    }

    public override void ResetAnomaly()
    {
        IsActive = false;

        if (blackFigureObject != null)
        {
            blackFigureObject.SetActive(false);
        }
    }
}
