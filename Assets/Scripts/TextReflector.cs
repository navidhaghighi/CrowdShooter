using UnityEngine;
using TMPro;

public class TextReflector : MonoBehaviour
{
    [Header("Source and Target TextMeshPro")]
    public TMP_Text sourceText;
    public TMP_Text targetText;

    void Update()
    {
        if (sourceText != null && targetText != null)
        {
            targetText.text = sourceText.text;
        }
    }
}
