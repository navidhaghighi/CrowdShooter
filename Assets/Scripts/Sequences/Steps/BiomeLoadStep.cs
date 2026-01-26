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
        RenderSettings.skybox = biome.skybox;

        // Ambient light
        if (biome.useAmbientColor)
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = biome.ambientLight;
        }
        else
        {
            RenderSettings.ambientMode = AmbientMode.Skybox;
        }



        // Environment prefab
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
            _directionalLight.transform.rotation = Quaternion.Euler(biome.directionalLightRotation);
        }

        // Reflections
        if (biome.useCustomReflection && biome.customReflectionSource != null)
        {
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflection = biome.customReflectionSource;
        }
        else
        {
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
        }

        RenderSettings.reflectionIntensity = biome.reflectionIntensity;
        RenderSettings.defaultReflectionResolution = biome.reflectionResolution;

        // Post-processing
        var volume = FindObjectOfType<Volume>();
        if (volume != null && biome.postProcessingProfile != null)
        {
            volume.profile = biome.postProcessingProfile;
        }
    }
}