using System.Collections;
using UnityEngine;

/// <summary>
/// Anomali 10: Bayangan seseorang melintas cepat.
/// Melintaskan GameObject bayangan secara berkala/otomatis saat anomali aktif.
/// </summary>
public class FastShadowAnomaly : BaseAnomaly
{
    [Header("Shadow Object & Movement Points")]
    [Tooltip("GameObject bayangan/sosok bayangan.")]
    [SerializeField] private GameObject shadowObject;

    [Tooltip("Titik awal pergerakan bayangan.")]
    [SerializeField] private Transform startPoint;

    [Tooltip("Titik akhir pergerakan bayangan.")]
    [SerializeField] private Transform endPoint;

    [Header("Movement Settings")]
    [Tooltip("Kecepatan pergerakan bayangan (default 10).")]
    [SerializeField] private float moveSpeed = 10f;

    [Tooltip("Delay detik pertama kali setelah player masuk loop.")]
    [SerializeField] private float initialDelay = 1f;

    [Tooltip("Jika true, bayangan akan melintas berulang kali setiap interval detik saat player di koridor.")]
    [SerializeField] private bool loopPass = true;

    [Tooltip("Interval jeda detik antara bayangan melintas jika loopPass = true (default 4 detik).")]
    [SerializeField] private float repeatInterval = 4f;

    private Coroutine shadowRoutine;

    private void Awake()
    {
        if (shadowObject != null) shadowObject.SetActive(false);
    }

    public override void EnableAnomaly()
    {
        IsActive = true;

        if (shadowObject == null || startPoint == null || endPoint == null)
        {
            Debug.LogWarning("[FastShadowAnomaly] ⚠️ Gagal jalan! ShadowObject, StartPoint, atau EndPoint BELUM DI-ASSIGN di Inspector!");
            return;
        }

        if (shadowRoutine != null) StopCoroutine(shadowRoutine);
        shadowRoutine = StartCoroutine(PassShadowRoutine());

        Debug.Log("[FastShadowAnomaly] 👤 Bayangan seseorang mulai melintas!");
    }

    public override void ResetAnomaly()
    {
        IsActive = false;

        if (shadowRoutine != null)
        {
            StopCoroutine(shadowRoutine);
            shadowRoutine = null;
        }

        if (shadowObject != null)
        {
            shadowObject.SetActive(false);
            if (startPoint != null) shadowObject.transform.position = startPoint.position;
        }
    }

    private IEnumerator PassShadowRoutine()
    {
        if (shadowObject == null || startPoint == null || endPoint == null) yield break;

        yield return new WaitForSeconds(initialDelay);

        while (IsActive)
        {
            shadowObject.transform.position = startPoint.position;
            shadowObject.SetActive(true);

            Debug.Log($"[FastShadowAnomaly] 💨 Bayangan sedang melintas dari {startPoint.name} ke {endPoint.name}...");

            while (Vector3.Distance(shadowObject.transform.position, endPoint.position) > 0.1f)
            {
                if (!IsActive) yield break;

                shadowObject.transform.position = Vector3.MoveTowards(
                    shadowObject.transform.position,
                    endPoint.position,
                    moveSpeed * Time.deltaTime
                );
                yield return null;
            }

            shadowObject.SetActive(false);

            if (!loopPass) break;

            yield return new WaitForSeconds(repeatInterval);
        }
    }
}
