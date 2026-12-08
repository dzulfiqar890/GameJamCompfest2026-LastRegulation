using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Anomali 1: Semua kursi di Open Classroom menghadap ke tembok.
/// MURNI HANYA MEMUTAR ROTASI Y tanpa mengubah atau menggeser posisi X, Y, Z kursi.
/// </summary>
public class ChairsFacingWallAnomaly : BaseAnomaly
{
    [Header("Chair Transforms")]
    [Tooltip("Daftar transform kursi yang akan diputar rotasinya saat anomali.")]
    [SerializeField] private List<Transform> chairs = new List<Transform>();

    [Tooltip("Sudut rotasi Y tambahan saat anomali aktif (default 180 derajat). Posisi tidak akan berubah.")]
    [SerializeField] private float yRotationOffset = 180f;

    [Header("GameObject Swap (Opsional)")]
    [Tooltip("GameObject set kursi normal (di-deactivate saat anomali).")]
    [SerializeField] private GameObject normalChairsGroup;

    [Tooltip("GameObject set kursi terbalik (di-activate saat anomali).")]
    [SerializeField] private GameObject reversedChairsGroup;

    private Dictionary<Transform, Quaternion> originalRotations = new Dictionary<Transform, Quaternion>();
    private Dictionary<Transform, Vector3> originalPositions = new Dictionary<Transform, Vector3>();

    private void Awake()
    {
        SaveOriginalTransforms();
    }

    private void SaveOriginalTransforms()
    {
        foreach (Transform chair in chairs)
        {
            if (chair != null)
            {
                if (!originalRotations.ContainsKey(chair)) originalRotations.Add(chair, chair.localRotation);
                if (!originalPositions.ContainsKey(chair)) originalPositions.Add(chair, chair.localPosition);
            }
        }
    }

    public override void EnableAnomaly()
    {
        IsActive = true;
        SaveOriginalTransforms();

        // Putar rotasi Y saja, posisi dipastikan TETAP persis di lokasi awal
        foreach (Transform chair in chairs)
        {
            if (chair != null)
            {
                chair.localPosition = originalPositions[chair]; // Kunci posisi agar tidak tergeser
                chair.localRotation = originalRotations[chair] * Quaternion.Euler(0, yRotationOffset, 0); // Putar rotasi saja
            }
        }

        if (normalChairsGroup != null) normalChairsGroup.SetActive(false);
        if (reversedChairsGroup != null) reversedChairsGroup.SetActive(true);

        Debug.Log("[ChairsFacingWallAnomaly] 🪑 Kursi diputar rotasinya menghadap tembok (Posisi Tetap)!");
    }

    public override void ResetAnomaly()
    {
        IsActive = false;

        // Kembalikan rotasi & posisi ke semula
        foreach (Transform chair in chairs)
        {
            if (chair != null)
            {
                if (originalPositions.ContainsKey(chair)) chair.localPosition = originalPositions[chair];
                if (originalRotations.ContainsKey(chair)) chair.localRotation = originalRotations[chair];
            }
        }

        if (normalChairsGroup != null) normalChairsGroup.SetActive(true);
        if (reversedChairsGroup != null) reversedChairsGroup.SetActive(false);
    }
}
