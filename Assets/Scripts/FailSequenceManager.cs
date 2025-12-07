using UnityEngine;
using System.Collections;

public class FailSequenceManager : MonoBehaviour, ILevelEvents
{
    [Header("References")]
    public Transform buildingTarget;          // The defended building
    public Renderer buildingRenderer;         // Renderer of the building mesh
    public Material capturedMaterial;         // Material to apply when captured
    public GameObject flagNeutral;            // Current flag
    public GameObject flagCapturedPrefab;     // Prefab of enemy flag

    [Header("Enemy Herd")]
    public float moveSpeed = 3f;
    public float fadeDuration = 1.5f;
    public Transform enemyHerdRoot;           // ✅ single root transform of herd

    public void OnLevelFailed(LevelData level)
    {
        PlayFailSequence(enemyHerdRoot);
    }

    public void OnLevelStarted(LevelData level)
    {
    }

    public void OnLevelWon(LevelData level) { }

    public void OnStartSequenceBegan()
    {
    }

    public void OnStartSequenceEnded()
    {
    }

    public void PlayFailSequence(Transform herdRoot)
    {
        StartCoroutine(FailSequenceRoutine(herdRoot));
    }

    private IEnumerator FailSequenceRoutine(Transform herdRoot)
    {
        herdRoot.gameObject.SetActive(true);
        // Step 1: Move herd root toward the building
        Vector3 startPos = herdRoot.position;
        Vector3 targetPos = buildingTarget.position;

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            herdRoot.position = Vector3.Lerp(startPos, targetPos, t / fadeDuration);

            // Fade all child renderers together
            foreach (Renderer rend in herdRoot.GetComponentsInChildren<Renderer>())
            {
                Color c = rend.material.color;
                c.a = Mathf.Lerp(1f, 0f, t / fadeDuration);
                rend.material.color = c;
            }

            yield return null;
        }

        // Step 2: Remove herd root after fade
        Destroy(herdRoot.gameObject);

        // Step 3: Swap flag
        if (flagNeutral != null) Destroy(flagNeutral);
        if (flagCapturedPrefab != null)
        {
            Instantiate(flagCapturedPrefab,
                buildingTarget.position + Vector3.up * 2f,
                Quaternion.identity,
                buildingTarget);
        }

        // Step 4: Change building material
        if (buildingRenderer != null && capturedMaterial != null)
        {
            buildingRenderer.material = capturedMaterial;
        }

        Debug.Log("Fail sequence complete: building captured!");
    }
}
