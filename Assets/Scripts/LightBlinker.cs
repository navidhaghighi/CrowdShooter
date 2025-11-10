using UnityEngine;

public class LightBlinker : MonoBehaviour
{
    private Light targetLight;         // Assign your Light component here
    public float blinkInterval = 0.5f; // Time between toggles (seconds)

    private float timer;

    private void Awake()
    {
        targetLight = GetComponent<Light>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= blinkInterval)
        {
            targetLight.enabled = !targetLight.enabled;
            timer = 0f;
        }
    }
}
