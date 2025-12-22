using UnityEngine;
using UnityEngine.Rendering;

public class BiomeLoadStep : MonoBehaviour, IGameplayStep
{
    private Light _directionalLight;
    [SerializeField]
    private BiomeSettings _settings;

    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }
    [SerializeField]
    private string _directionalLightKey = "DirectionalLight";

    public void Run()
    {
        try
        {
            ApplyBiome(_settings);
            IsSuccessful = true;
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"BiomeLoadStep failed: {ex.Message}");
            IsSuccessful = false;
        }
        finally
        {
            IsFinished = true;
        }
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }

    private void ApplyBiome(BiomeSettings biome)
    {
        // Skybox
        UnityEngine.RenderSettings.skybox = biome.skybox;

        // Ambient light
        UnityEngine.RenderSettings.ambientLight = biome.ambientLight;

        // Fog
        UnityEngine.RenderSettings.fogColor = biome.fogColor;
        UnityEngine.RenderSettings.fogDensity = biome.fogDensity;

        // Environment prefab (only instantiate if not already registered)
        if (!LevelContext.Instance.HasObject("CurrentEnvironment"))
        {
            GameObject environmentInstance = Instantiate(biome.environmentPrefab, Vector3.zero, Quaternion.identity);
            LevelContext.Instance.RegisterObject("CurrentEnvironment", environmentInstance);
        }

        // Directional light
        var dirLight = LevelContext.Instance.GetObject<Light>(_directionalLightKey);
        if (dirLight != null)
        {
            _directionalLight = dirLight;
            _directionalLight.color = biome.directionalLightColor;
            _directionalLight.intensity = biome.ScaledDirectionalIntensity;
        }

        // Environment reflections (only intensity + resolution, source stays Skybox)
        UnityEngine.RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
        UnityEngine.RenderSettings.reflectionIntensity = biome.reflectionIntensity;
        UnityEngine.RenderSettings.defaultReflectionResolution = biome.reflectionResolution;

        // Post-processing (optional)
        /*
        if (biome.postProcessVolume != null)
        {
            biome.postProcessVolume.profile = biome.postProcessingProfile;
        }
        */
    }
}