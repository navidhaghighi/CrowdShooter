using UnityEngine;
using TMPro;

public class FloatingLabel : MonoBehaviour
{
    [SerializeField] private float floatSpeed = 1f;
    [SerializeField] private float lifetime = 1.5f;
    [SerializeField] private TextMeshProUGUI text;

    private Color startColor;
    private float elapsed;
    public event System.Action OnDestroyed;

    void Awake()
    {
        if (text != null)
            startColor = text.color;
    }

    public void Initialize(string message, Color color)
    {
        if (text == null) return;
        text.text = message;
        text.color = color;
        startColor = color;
        elapsed = 0f;
    }

    public void UpdateText(string message, Color color)
    {
        if (text == null) return;
        text.text = message;
        text.color = color;
        startColor = color;
        elapsed = 0f; // reset fade timer when updated
    }

    void Update()
    {
        elapsed += Time.deltaTime;

        // Move upward
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;

        // Fade out gradually
        if (text != null)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsed / lifetime);
            text.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
        }

        if (elapsed >= lifetime)
        {
            OnDestroyed?.Invoke();
            Destroy(gameObject);
        }
    }
}