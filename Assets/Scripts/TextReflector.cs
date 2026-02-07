using UnityEngine;
using TMPro;
using RTLTMPro;

public class TextReflector : MonoBehaviour
{
    [Header("Source and Target TextMeshPro")]
    public RTLTextMeshPro sourceText;
    public RTLTextMeshPro targetText;

    void Update()
    {
        if (sourceText != null && targetText != null)
        {
            targetText.text = sourceText.text;
        }
    }
}
