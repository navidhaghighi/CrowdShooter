using UnityEngine;
using TMPro;
using RTLTMPro;

public class TMPtoRTLConverter : MonoBehaviour
{
    [UnityEngine.ContextMenu("Convert TMP to RTL TMP")]
    void Convert()
    {
        foreach (var tmp in FindObjectsOfType<TextMeshProUGUI>())
        {
            var go = tmp.gameObject;
            string text = tmp.text;
            var font = tmp.font;
            var color = tmp.color;
            var size = tmp.fontSize;

            DestroyImmediate(tmp);

            var rtl = go.AddComponent<RTLTextMeshPro>();
            rtl.text = text;
            rtl.font = font;
            rtl.color = color;
            rtl.fontSize = size;
        }
    }
}