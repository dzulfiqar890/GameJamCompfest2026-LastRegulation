using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Anomali 12: Semua meja di Open Classroom menghadap ke pintu.
/// MURNI HANYA MEMUTAR ROTASI Y tanpa mengubah atau menggeser posisi X, Y, Z meja.
/// </summary>
public class TablesFacingDoorAnomaly : BaseAnomaly
{
    [Header("Mode 1: Transform Rotation (Rekomendasi)")]
    [Tooltip("Daftar transform meja yang akan diputar rotasinya saat anomali.")]
    [SerializeField] private List<Transform> tables = new List<Transform>();

    [Tooltip("Sudut rotasi Y tambahan saat anomali aktif (default 180 derajat). Posisi tidak akan berubah.")]
    [SerializeField] private float yRotationOffset = 180f;

    [Header("Mode 2: GameObject Swap (Opsional)")]
    [Tooltip("GameObject set meja normal (di-deactivate saat anomali).")]
    [SerializeField] private GameObject normalTablesGroup;

    [Tooltip("GameObject set meja terbalik (di-activate saat anomali).")]
    [SerializeField] private GameObject rotatedTablesGroup;

    private Dictionary<Transform, Quaternion> originalRotations = new Dictionary<Transform, Quaternion>();
    private Dictionary<Transform, Vector3> originalPositions = new Dictionary<Transform, Vector3>();

    private void Awake()
    {
        SaveOriginalTransforms();
    }

    private void SaveOriginalTransforms()
    {
        foreach (Transform table in tables)
        {
            if (table != null)
            {
                if (!originalRotations.ContainsKey(table)) originalRotations.Add(table, table.localRotation);
                if (!originalPositions.ContainsKey(table)) originalPositions.Add(table, table.localPosition);
            }
        }
    }

    public override void EnableAnomaly()
    {
        IsActive = true;
        SaveOriginalTransforms();

        // Mode 1: Rotasi transform (posisi dipastikan tetap)
        foreach (Transform table in tables)
        {
            if (table != null)
            {
                table.localPosition = originalPositions[table]; // Kunci posisi
                table.localRotation = originalRotations[table] * Quaternion.Euler(0, yRotationOffset, 0); // Putar rotasi saja
            }
        }

        // Mode 2: Swap GameObject
        if (normalTablesGroup != null) normalTablesGroup.SetActive(false);
        if (rotatedTablesGroup != null) rotatedTablesGroup.SetActive(true);

        Debug.Log("[TablesFacingDoorAnomaly] 🪑 Meja-meja diputar menghadap pintu (Posisi Tetap)!");
    }

    public override void ResetAnomaly()
    {
        IsActive = false;

        // Kembalikan rotasi & posisi ke semula
        foreach (Transform table in tables)
        {
            if (table != null)
            {
                if (originalPositions.ContainsKey(table)) table.localPosition = originalPositions[table];
                if (originalRotations.ContainsKey(table)) table.localRotation = originalRotations[table];
            }
        }

        if (normalTablesGroup != null) normalTablesGroup.SetActive(true);
        if (rotatedTablesGroup != null) rotatedTablesGroup.SetActive(false);
    }
}
