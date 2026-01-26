using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Biome Settings")]
public class BiomeSettings : ScriptableObject
{
    [Header("Environment")]
    public GameObject environmentPrefab;
    public Material skybox;

    [Header("Lighting")]
    public Color ambientLight;
    public Color directionalLightColor;
    public float directionalLightIntensity;
    [Tooltip("Scales the directional light intensity. Use values between 0.1 and 1.0 for subtle control.")]
    public float intensityMultiplier = 1f;


    [Header("Environment Reflections")]
    [Tooltip("Controls the Environment Reflections Intensity Multiplier in Lighting settings.")]
    public float reflectionIntensity = 1f;
    public int reflectionResolution = 128;

    [Header("Post Processing")]
    public VolumeProfile postProcessingProfile;

    /// <summary>
    /// Returns the scaled directional light intensity.
    /// </summary>
    public float ScaledDirectionalIntensity => directionalLightIntensity * intensityMultiplier;

    [Header("Ambient Settings")]
    [Tooltip("Use Color instead of Skybox for ambient lighting.")]
    public bool useAmbientColor = true;

    [Header("Reflection Settings")]
    [Tooltip("Use custom reflection source instead of skybox.")]
    public bool useCustomReflection = true;
    public Cubemap customReflectionSource;

    [Header("Directional Light Rotation")]
    [Tooltip("Euler angles for directional light rotation.")]
    public Vector3 directionalLightRotation = new Vector3(30f, -45f, 0f);
}