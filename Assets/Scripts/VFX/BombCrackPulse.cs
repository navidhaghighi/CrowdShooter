using UnityEngine;

public class BombCrackPulse : MonoBehaviour
{
    [SerializeField] private Renderer bombRenderer;
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float minIntensity = 1f;
    [SerializeField] private float maxIntensity = 4f;

    private MaterialPropertyBlock mpb;

    void Awake()
    {
        mpb = new MaterialPropertyBlock();
    }

    void Update()
    {
        float pulse = Mathf.Lerp(minIntensity, maxIntensity, (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f);
        mpb.SetFloat("_CrackIntensity", pulse);
        bombRenderer.SetPropertyBlock(mpb);
    }
}
