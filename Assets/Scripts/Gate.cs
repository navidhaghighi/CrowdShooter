using TMPro;
using UnityEngine;

public class Gate : MonoBehaviour
{
    [Header("Rotation Settings")]
    public Vector3 customRotation = Vector3.zero; // Set this in Inspector
    public int factor = 1; // Default multiplier
    public TextMeshProUGUI factorLabel; // Optional: shows current factor visually

    void Start()
    {
        transform.rotation = Quaternion.Euler(customRotation);
        UpdateLabel();
    }


    public void ModifyFactor()
    {
        factor += 1;
        UpdateLabel();
    }

    void UpdateLabel()
    {
        if (factorLabel != null)
        {
            factorLabel.text = (factor >= 0 ? "×" : "−") + Mathf.Abs(factor);
        }
    }

}
