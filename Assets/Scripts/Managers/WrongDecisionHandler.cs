using System.Collections;
using UnityEngine;

/// <summary>
/// Menangani konsekuensi keputusan SALAH:
/// 1. Matikan lampu (semua Light)
/// 2. Fade ke hitam
/// 3. Spawn player kembali
/// 4. Reset jam ke 09:00
/// 5. Reset anomali
/// 6. Fade kembali ke normal
///
/// Mendengarkan RuleManager.OnDecisionEvaluated(false).
/// </summary>
public class WrongDecisionHandler : MonoBehaviour
{
    [Header("Lights")]
    [Tooltip("Daftar Light yang dimatikan saat keputusan salah.")]
    [SerializeField] private Light[] corridorLights;

    [Header("Fade Settings")]
    [Tooltip("CanvasGroup (Full-screen overlay hitam) untuk efek fade.")]
    [SerializeField] private CanvasGroup fadeOverlay;

    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private float blackoutDuration = 1.5f;

    [Header("Optional Audio")]
    [SerializeField] private AudioSource wrongAudioSource;
    [SerializeField] private AudioClip wrongSound;

    private Coroutine wrongRoutine;

    private void OnEnable() => RuleManager.OnDecisionEvaluated += OnDecisionEvaluated;
    private void OnDisable() => RuleManager.OnDecisionEvaluated -= OnDecisionEvaluated;

    private void OnDecisionEvaluated(bool isCorrect)
    {
        if (isCorrect) return;

        if (wrongRoutine != null) StopCoroutine(wrongRoutine);
        wrongRoutine = StartCoroutine(WrongSequence());
    }

    private IEnumerator WrongSequence()
    {
        Debug.Log("[WrongDecisionHandler] ❌ Memulai Wrong Decision Sequence...");

        // 1. Mainkan suara salah (opsional)
        if (wrongAudioSource != null && wrongSound != null)
        {
            wrongAudioSource.PlayOneShot(wrongSound);
        }

        // 2. Matikan lampu
        SetLights(false);

        // 3. Fade ke hitam
        yield return StartCoroutine(Fade(0f, 1f, fadeDuration));

        // 4. Blackout sebentar
        yield return new WaitForSeconds(blackoutDuration);

        // 5. Reset semua sistem
        TimeManager.Instance?.ResetTime();
        AnomalyManager.Instance?.ResetAllAnomalies();
        LoopManager.Instance?.ResetLoop();
        LoopManager.Instance?.TriggerLoopTransition(); // Teleport ke spawn

        // 6. Nyalakan lampu kembali
        SetLights(true);

        // 7. Fade kembali ke normal (terang)
        yield return StartCoroutine(Fade(1f, 0f, fadeDuration));

        Debug.Log("[WrongDecisionHandler] ✅ Wrong Sequence selesai. Player kembali ke awal.");
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        if (fadeOverlay == null) yield break;

        fadeOverlay.gameObject.SetActive(true);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            fadeOverlay.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }

        fadeOverlay.alpha = to;
        if (to <= 0f) fadeOverlay.gameObject.SetActive(false);
    }

    private void SetLights(bool on)
    {
        foreach (Light light in corridorLights)
        {
            if (light != null) light.enabled = on;
        }
    }
}
