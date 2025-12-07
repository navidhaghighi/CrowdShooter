using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Biome Settings")]
public class BiomeSettings : ScriptableObject
{
    public Material skybox;
    public Color ambientLight;
    public Color fogColor;
    public float fogDensity;
    public Color directionalLightColor;
    public float directionalLightIntensity;
    public VolumeProfile postProcessingProfile;
}