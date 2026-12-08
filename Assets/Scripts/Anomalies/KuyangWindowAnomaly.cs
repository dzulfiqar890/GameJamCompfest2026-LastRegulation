using System.Collections;
using UnityEngine;

/// <summary>
/// Anomali 14: Kuyang melintas di luar jendela.
/// Menggerakkan GameObject Kuyang melintasi jendela luar dari titik A ke titik B via Coroutine.
/// </summary>
public class KuyangWindowAnomaly : BaseAnomaly
{
    [Header("Kuyang Object & Waypoints")]
    [Tooltip("GameObject 3D Kuyang.")]
    [SerializeField] private GameObject kuyangObject;

    [Tooltip("Titik awal tempat Kuyang muncul di luar jendela.")]
    [SerializeField] private Transform startPoint;

    [Tooltip("Titik akhir tempat Kuyang hilang di luar jendela.")]
    [SerializeField] private Transform endPoint;

    [Header("Movement Settings")]
    [Tooltip("Kecepatan melintas Kuyang.")]
    [SerializeField] private float moveSpeed = 5f;

    [Tooltip("Delay detik sebelum Kuyang melintas setelah enter loop.")]
    [SerializeField] private float delayBeforePass = 2f;

    private Coroutine kuyangRoutine;

    private void Awake()
    {
        if (kuyangObject != null) kuyangObject.SetActive(false);
    }

    public override void EnableAnomaly()
    {
        IsActive = true;

        if (kuyangRoutine != null) StopCoroutine(kuyangRoutine);
        kuyangRoutine = StartCoroutine(PassKuyangRoutine());

        Debug.Log("[KuyangWindowAnomaly] 🩸 Kuyang akan melintas di luar jendela!");
    }

    public override void ResetAnomaly()
    {
        IsActive = false;

        if (kuyangRoutine != null)
        {
            StopCoroutine(kuyangRoutine);
            kuyangRoutine = null;
        }

        if (kuyangObject != null)
        {
            kuyangObject.SetActive(false);
            if (startPoint != null) kuyangObject.transform.position = startPoint.position;
        }
    }

    private IEnumerator PassKuyangRoutine()
    {
        if (kuyangObject == null || startPoint == null || endPoint == null) yield break;

        kuyangObject.transform.position = startPoint.position;
        kuyangObject.SetActive(false);

        yield return new WaitForSeconds(delayBeforePass);

        if (!IsActive) yield break;

        kuyangObject.SetActive(true);

        while (Vector3.Distance(kuyangObject.transform.position, endPoint.position) > 0.1f)
        {
            kuyangObject.transform.position = Vector3.MoveTowards(
                kuyangObject.transform.position,
                endPoint.position,
                moveSpeed * Time.deltaTime
            );
            yield return null;
        }

        kuyangObject.SetActive(false);
    }
}
