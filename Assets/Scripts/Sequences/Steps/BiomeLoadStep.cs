using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class BiomeLoadStep : IGameplayStep
{
    private Light _directionalLight;
    private readonly BiomeSettings _settings;
    private bool _isFinished;
    private bool _isSuccessful;

    public BiomeLoadStep(BiomeSettings settings)
    {
        _settings = settings;
    }

    public bool IsFinished => _isFinished;
    public bool IsSuccessful => _isSuccessful;

    public void Run()
    {
        try
        {
            ApplyBiome(_settings);
            _isSuccessful = true;
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"BiomeLoadStep failed: {ex.Message}");
            _isSuccessful = false;
        }
        finally
        {
            _isFinished = true;
        }
    }

    public void Reset()
    {
        _isFinished = false;
        _isSuccessful = false;
    }

    private void ApplyBiome(BiomeSettings biome)
    {
        // Skybox
        UnityEngine. RenderSettings.skybox = biome.skybox;

        // Ambient light
        UnityEngine.RenderSettings.ambientLight = biome.ambientLight;

        // Fog
        UnityEngine.RenderSettings.fogColor = biome.fogColor;
        UnityEngine.RenderSettings.fogDensity = biome.fogDensity;


        // Directional light
        if (_directionalLight != null)
        {
            _directionalLight.color = biome.directionalLightColor;
            _directionalLight.intensity = biome.directionalLightIntensity;
        }

        // Post-processing
       /* if (biome.postProcessVolume != null)
        {
            biome.postProcessVolume.profile = biome.postProcessingProfile;
        }*/
    }
}