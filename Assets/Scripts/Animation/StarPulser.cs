using UnityEngine;

public class StarPulser : MonoBehaviour,IGateValueReaction
{
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseScale = 0.1f;

    private Vector3 initialScale;

    public void OnGateValueChanged(int value)
    {
        if(value==0)
            enabled = false;
    }

    void Start()
    {
        initialScale = transform.localScale;
    }

    void Update()
    {
        float scaleOffset = Mathf.Sin(Time.time * pulseSpeed) * pulseScale;
        transform.localScale = initialScale + Vector3.one * scaleOffset;
    }
}
