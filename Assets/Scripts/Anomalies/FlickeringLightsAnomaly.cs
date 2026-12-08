using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Anomali 3: Lampu koridor berkedip-kedip.
/// Mengontrol intensitas Light component dan/atau GameObject visual lampu.
/// </summary>
public class FlickeringLightsAnomaly : BaseAnomaly
{
    [Header("Lights Setup")]
    [Tooltip("Daftar Light component yang akan dibuat berkedip.")]
    [SerializeField] private List<Light> targetLights = new List<Light>();

    [Tooltip("Daftar GameObject lampu/emissive (opsional jika ingin me-toggle MeshRenderer/Light GameObject).")]
    [SerializeField] private List<GameObject> lightGameObjects = new List<GameObject>();

    [Header("Flicker Settings")]
    [SerializeField] private float minFlickerInterval = 0.05f;
    [SerializeField] private float maxFlickerInterval = 0.3f;
    [SerializeField] private float minIntensity = 0f;
    [SerializeField] private float maxIntensity = 2f;

    private Dictionary<Light, float> originalIntensities = new Dictionary<Light, float>();
    private Coroutine flickerCoroutine;

    private void Awake()
    {
        foreach (Light light in targetLights)
        {
            if (light != null && !originalIntensities.ContainsKey(light))
            {
                originalIntensities.Add(light, light.intensity);
            }
        }
    }

    public override void EnableAnomaly()
    {
        IsActive = true;

        if (flickerCoroutine != null) StopCoroutine(flickerCoroutine);
        flickerCoroutine = StartCoroutine(FlickerRoutine());

        Debug.Log("[FlickeringLightsAnomaly] 💡 Lampu koridor mulai berkedip-kedip!");
    }

    public override void ResetAnomaly()
    {
        IsActive = false;

        if (flickerCoroutine != null)
        {
            StopCoroutine(flickerCoroutine);
            flickerCoroutine = null;
        }

        // Restore original light intensity
        foreach (var kvp in originalIntensities)
        {
            if (kvp.Key != null)
            {
                kvp.Key.intensity = kvp.Value;
                kvp.Key.enabled = true;
            }
        }

        foreach (GameObject go in lightGameObjects)
        {
            if (go != null) go.SetActive(true);
        }
    }

    private IEnumerator FlickerRoutine()
    {
        while (IsActive)
        {
            float randomInterval = Random.Range(minFlickerInterval, maxFlickerInterval);

            foreach (Light light in targetLights)
            {
                if (light != null)
                {
                    light.intensity = Random.Range(0f, 1f) > 0.3f ? Random.Range(minIntensity, maxIntensity) : 0f;
                }
            }

            foreach (GameObject go in lightGameObjects)
            {
                if (go != null)
                {
                    go.SetActive(Random.value > 0.3f);
                }
            }

            yield return new WaitForSeconds(randomInterval);
        }
    }
}
