using UnityEngine;

/// <summary>
/// Anomali 15: Langit berubah menjadi merah.
/// Mengubah warna Directional Light, Skybox Material, atau Ambient Light ke warna merah gelap.
/// </summary>
public class RedSkyAnomaly : BaseAnomaly
{
    [Header("Lighting References")]
    [Tooltip("Directional Light utama di scene.")]
    [SerializeField] private Light directionalLight;

    [Tooltip("Warna Directional Light saat anomali aktif (default Merah Horor).")]
    [SerializeField] private Color anomalyLightColor = new Color(0.8f, 0.05f, 0.05f, 1f);

    [Header("Skybox & Ambient Setup (Opsional)")]
    [Tooltip("Material Skybox merah saat anomali (opsional).")]
    [SerializeField] private Material redSkyboxMaterial;

    [Tooltip("Ubah warna ambient light ke merah gelap.")]
    [SerializeField] private bool changeAmbientColor = true;
    [SerializeField] private Color anomalyAmbientColor = new Color(0.4f, 0.02f, 0.02f, 1f);

    private Color originalLightColor;
    private Material originalSkyboxMaterial;
    private Color originalAmbientColor;

    private void Awake()
    {
        if (directionalLight != null)
        {
            originalLightColor = directionalLight.color;
        }

        originalSkyboxMaterial = RenderSettings.skybox;
        originalAmbientColor = RenderSettings.ambientLight;
    }

    public override void EnableAnomaly()
    {
        IsActive = true;

        if (directionalLight != null)
        {
            if (originalLightColor == default) originalLightColor = directionalLight.color;
            directionalLight.color = anomalyLightColor;
        }

        if (redSkyboxMaterial != null)
        {
            RenderSettings.skybox = redSkyboxMaterial;
        }

        if (changeAmbientColor)
        {
            RenderSettings.ambientLight = anomalyAmbientColor;
        }

        Debug.Log("[RedSkyAnomaly] 🔴 Langit dan pencahayaan berubah MERAH!");
    }

    public override void ResetAnomaly()
    {
        IsActive = false;

        if (directionalLight != null)
        {
            directionalLight.color = originalLightColor;
        }

        if (originalSkyboxMaterial != null)
        {
            RenderSettings.skybox = originalSkyboxMaterial;
        }

        if (changeAmbientColor)
        {
            RenderSettings.ambientLight = originalAmbientColor;
        }
    }
}
