using System.Collections;
using TMPro;
using UnityEngine;

public class TypewriterEffect : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public float typeSpeed = 0.05f;

    private Coroutine typingCoroutine;
    private string cachedText;

    void OnEnable()
    {
        if (textComponent != null)
        {
            cachedText = textComponent.text;
            textComponent.text = "";

            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

            typingCoroutine = StartCoroutine(TypeText());
        }
    }

    private IEnumerator TypeText()
    {
        foreach (char c in cachedText)
        {
            textComponent.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }
    }
}
