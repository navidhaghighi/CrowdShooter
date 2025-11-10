using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;
    public float duration = 0.2f;
    public float magnitude = 0.2f;

    private Vector3 originalPos;
    private float elapsed;
    private bool isShaking;

    private void Awake()
    {
        Instance = this;
    }

    public void Shake()
    {
        if (!isShaking)
        {
            originalPos = transform.localPosition;
            elapsed = 0f;
            isShaking = true;
        }
    }

    void Update()
    {
        if (!isShaking) return;

        if (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            transform.localPosition = originalPos + new Vector3(x, y, 0f);
            elapsed += Time.deltaTime;
        }
        else
        {
            transform.localPosition = originalPos;
            isShaking = false;
        }
    }
}
