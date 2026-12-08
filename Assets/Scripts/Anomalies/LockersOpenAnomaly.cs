using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Anomali 7: Beberapa pintu loker HILANG / TERSEMBUNYI.
/// Menyembunyikan pintu-pintu loker saat anomali aktif dan memunculkannya kembali saat reset.
/// </summary>
public class LockersOpenAnomaly : BaseAnomaly
{
    [Header("Locker Door Objects")]
    [Tooltip("Daftar GameObject pintu loker yang akan HILANG saat anomali.")]
    [SerializeField] private List<GameObject> lockerDoorsToHide = new List<GameObject>();

    public override void EnableAnomaly()
    {
        IsActive = true;

        // Sembunyikan pintu-pintu loker
        foreach (GameObject lockerDoor in lockerDoorsToHide)
        {
            if (lockerDoor != null)
            {
                lockerDoor.SetActive(false);
            }
        }

        Debug.Log("[LockersOpenAnomaly] 🗄️ Beberapa pintu loker HILANG!");
    }

    public override void ResetAnomaly()
    {
        IsActive = false;

        // Munculkan kembali pintu-pintu loker
        foreach (GameObject lockerDoor in lockerDoorsToHide)
        {
            if (lockerDoor != null)
            {
                lockerDoor.SetActive(true);
            }
        }
    }
}
