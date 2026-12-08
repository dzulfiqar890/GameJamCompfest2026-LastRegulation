using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Anomali 5: Semua pintu kelas HILANG / TERSEMBUNYI, KECUALI pintu BK (Pintu BK tetap ada).
/// </summary>
public class ClassDoorsOpenAnomaly : BaseAnomaly
{
    [Header("Door References")]
    [Tooltip("Daftar GameObject / Transform pintu kelas yang akan HILANG saat anomali.")]
    [SerializeField] private List<GameObject> classroomDoors = new List<GameObject>();

    [Tooltip("GameObject pintu BK (akan dipastikan TETAP ADA / AKTIF).")]
    [SerializeField] private GameObject bkDoor;

    public override void EnableAnomaly()
    {
        IsActive = true;

        // Semuanya pintu kelas di-HILANG-kan (SetActive false)
        foreach (GameObject door in classroomDoors)
        {
            if (door != null)
            {
                door.SetActive(false);
            }
        }

        // Pintu BK dipastikan TETAP ADA
        if (bkDoor != null)
        {
            bkDoor.SetActive(true);
        }

        Debug.Log("[ClassDoorsOpenAnomaly] 🚪 Semua pintu kelas HILANG kecuali Pintu BK!");
    }

    public override void ResetAnomaly()
    {
        IsActive = false;

        // Munculkan kembali seluruh pintu kelas
        foreach (GameObject door in classroomDoors)
        {
            if (door != null)
            {
                door.SetActive(true);
            }
        }

        if (bkDoor != null)
        {
            bkDoor.SetActive(true);
        }
    }
}
