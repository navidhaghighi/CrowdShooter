using UnityEngine;
using TMPro;
using System.Collections;

public class SoldierChangeLabel : MonoBehaviour, IOnGateChangedSoldiers
{
    [Header("Floating Label Settings")]
    public GameObject labelPrefab;
    public RectTransform labelParent; // ✅ Parent for anchoring
    public float floatDuration = 1.5f;
    public float floatSpeed = 1f;
    public Color gainColor = Color.green;
    public Color lossColor = Color.red;

    [SerializeField] private Vector3 labelOffset = new Vector3(0, 150f, 0); // default offset upward

    private int pendingLosses = 0;
    private Coroutine lossCoroutine;

    public void OnGateChangedSoldiers(int changeAmount)
    {
        if (labelPrefab == null || labelParent == null) return;

        if (changeAmount > 0)
        {
            SpawnFloatingLabel(changeAmount, gainColor);
        }
        else
        {
            pendingLosses += Mathf.Abs(changeAmount);
            if (lossCoroutine == null)
                lossCoroutine = StartCoroutine(FlushLosses());
        }
    }

    private IEnumerator FlushLosses()
    {
        yield return new WaitForSeconds(0.8f);

        if (pendingLosses > 0)
        {
            SpawnFloatingLabel(-pendingLosses, lossColor);
            pendingLosses = 0;
        }

        lossCoroutine = null;
    }

    private void SpawnFloatingLabel(int amount, Color color)
    {
        GameObject labelObj = Instantiate(labelPrefab);
        RectTransform rect = labelObj.GetComponent<RectTransform>();

        // ✅ Parent under assigned RectTransform
        rect.SetParent(labelParent, false);
        rect.anchoredPosition = labelOffset;

        TextMeshProUGUI tmp = labelObj.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp != null)
        {
            tmp.text = (amount > 0 ? "+" : "") + amount.ToString();
            tmp.color = color;
        }

        StartCoroutine(FloatAndFade(labelObj, tmp));
    }

    private IEnumerator FloatAndFade(GameObject labelObj, TextMeshProUGUI tmp)
    {
        float elapsed = 0f;
        RectTransform rect = labelObj.GetComponent<RectTransform>();
        Vector2 startPos = rect.anchoredPosition;
        Color startColor = tmp.color;

        while (elapsed < floatDuration)
        {
            elapsed += Time.deltaTime;

            rect.anchoredPosition = startPos + Vector2.up * (elapsed * floatSpeed * 50f);
            float alpha = Mathf.Lerp(1f, 0f, elapsed / floatDuration);
            tmp.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            yield return null;
        }

        Destroy(labelObj);
    }
}
