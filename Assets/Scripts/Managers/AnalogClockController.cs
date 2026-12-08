using UnityEngine;

/// <summary>
/// Menggerakkan jarum jam analog (model 3D) berdasarkan CurrentHour dari TimeManager.
/// </summary>
public class AnalogClockController : MonoBehaviour
{
    [Header("Jarum Jam (Hour Hand)")]
    [Tooltip("Transform jarum JAM (Hour Hand) pada model jam analog Anda.")]
    [SerializeField] private Transform hourHand;

    [Header("Rotasi Settings")]
    [Tooltip("Jam berapa yang ditunjukkan oleh jarum model 3D Anda saat rotasinya 0 (default import model).\nMisal: Jika model bawaan Anda jarumnya menunjuk ke angka 9, isi 9. Jika tegak lurus ke atas (jam 12), isi 12.")]
    [SerializeField] private int modelDefaultHour = 12;

    [Tooltip("Sumbu rotasi jarum jam. Default = Z (0, 0, -1) untuk putaran searah jarum jam.")]
    [SerializeField] private Vector3 rotationAxis = Vector3.back;

    [Tooltip("Derajat per 1 jam (default 30° = 360° / 12 jam).")]
    [SerializeField] private float degreesPerHour = 30f;

    [Tooltip("Kecepatan animasi jarum jam berpindah ke posisi baru (Slerp speed). 0 = Instan.")]
    [SerializeField] private float animationSpeed = 2f;

    private Quaternion targetRotation;
    private Quaternion initialLocalRotation;

    private void OnEnable() => TimeManager.OnHourChanged += UpdateClock;
    private void OnDisable() => TimeManager.OnHourChanged -= UpdateClock;

    private void Awake()
    {
        if (hourHand != null)
        {
            // Simpan rotasi awal model agar tidak terganggu rotasi parent-nya
            initialLocalRotation = hourHand.localRotation;
        }
    }

    private void Start()
    {
        if (TimeManager.Instance != null)
        {
            UpdateClock(TimeManager.Instance.CurrentHour);
        }
    }

    private void Update()
    {
        if (hourHand != null && animationSpeed > 0)
        {
            hourHand.localRotation = Quaternion.Slerp(
                hourHand.localRotation,
                targetRotation,
                Time.deltaTime * animationSpeed
            );
        }
    }

    private void UpdateClock(int hour)
    {
        if (hourHand == null)
        {
            Debug.LogWarning("[AnalogClockController] Hour Hand belum di-assign di Inspector!");
            return;
        }

        // Hitung selisih jam dari posisi default model
        float hourDifference = hour - modelDefaultHour;
        float angle = hourDifference * degreesPerHour;

        // Ambil rotasi awal model dan tambahkan sudut rotasinya
        targetRotation = initialLocalRotation * Quaternion.AngleAxis(angle, rotationAxis.normalized);

        if (animationSpeed <= 0)
        {
            hourHand.localRotation = targetRotation;
        }

        Debug.Log($"[AnalogClockController] 🕐 Jam {hour:D2}:00 -> Memutar jarum sebesar {angle}° dari posisi model bawaan.");
    }
}
