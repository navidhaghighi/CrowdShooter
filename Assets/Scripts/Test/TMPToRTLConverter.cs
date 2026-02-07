using UnityEngine;
using TMPro;
using RTLTMPro;

public class TMPToRTLConverter : MonoBehaviour
{
    [UnityEngine.ContextMenu("Convert TMP to RTLTMP")]
    void Convert()
    {
        // Find all TMP text components in the scene
        var tmps = FindObjectsOfType<TextMeshProUGUI>(true);

        foreach (var tmp in tmps)
        {
            // Skip if it's already RTLTextMeshPro
            if (tmp is RTLTextMeshPro)
                continue;

            // Save existing properties
            string text = tmp.text;
            FontStyles fontStyle = tmp.fontStyle;
            Color color = tmp.color;
            TMP_FontAsset font = tmp.font;
            int fontSize = (int)tmp.fontSize;

            // Get parent and index
            Transform parent = tmp.transform.parent;
            int siblingIndex = tmp.transform.GetSiblingIndex();

            // Destroy old TMP
            DestroyImmediate(tmp);

            // Add RTLTMP instead
            var rtl = parent.gameObject.AddComponent<RTLTextMeshPro>();
            if (rtl == null)
            {
                Debug.LogError("Failed to add RTLTextMeshPro component.");
                continue;
            }

            // Restore properties
            rtl.text = text;
            rtl.fontStyle = fontStyle;
            rtl.color = color;
            rtl.font = font;
            rtl.fontSize = fontSize;

            // Keep hierarchy order
            rtl.transform.SetSiblingIndex(siblingIndex);

            Debug.Log($"Converted {rtl.name} to RTLTextMeshPro");
        }
    }
}