using System.Collections;
using UnityEngine;

public class VolcanoEruption : MonoBehaviour
{
    public ParticleSystem lavaBurst;
    public ParticleSystem smokePlume;
    public ParticleSystem ashDrift;
    public ParticleSystem glowHaze;
    public Light eruptionLight;

    public IEnumerator Erupt()
    {
        lavaBurst.Play();
        glowHaze.Play();
        smokePlume.Play();

        // Light pulse
        eruptionLight.intensity = 5f;
        yield return new WaitForSeconds(0.3f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime;
            eruptionLight.intensity = Mathf.Lerp(5f, 0f, t);
            yield return null;
        }
    }
}