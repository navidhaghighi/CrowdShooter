using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BeamUpSoldiersAtTargetStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    private List<Transform> objectsToCheck = new List<Transform>();
    [SerializeField] private string targetKey;
    private Transform target;

    [Header("Movement Settings")]
    [SerializeField] private float threshold = 0.3f;   // Z distance threshold
    [SerializeField] private float moveSpeed = 1.5f;   // ground move speed
    [SerializeField] private float shrinkSpeed = 0.5f; // pre‑beam shrink

    [Header("Beam Settings")]
    [SerializeField] private float beamDuration = 0.4f; // beam time
    [SerializeField] private float beamDistance = 2f;   // how far they travel along the beam
    [SerializeField] private Vector3 beamDirection = new Vector3(1f, 1f, 0f); // 45° diagonal (normalized)

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
        objectsToCheck.Clear();
    }

    public void Run()
    {
        target = LevelContext.Instance.GetObject<Transform>(targetKey);

        var herd = LevelContext.Instance.GetObject<SoldierHerdController>(ContextObjectKeys.soldierHerdKey);
        if (herd != null)
        {
            foreach (var item in herd.GetAllSoldiers().ToList())
            {
                if (item != null)
                    objectsToCheck.Add(item.transform);
            }
        }

        StartCoroutine(BeamUpRoutine());
    }

    private IEnumerator BeamUpRoutine()
    {
        while (objectsToCheck.Any(obj => obj != null && obj.gameObject.activeSelf))
        {
            foreach (var obj in objectsToCheck)
            {
                if (obj == null || !obj.gameObject.activeSelf) continue;

                // ✅ Move only in XZ plane toward target
                Vector3 targetXZ = new Vector3(target.position.x, obj.position.y, target.position.z);
                obj.position = Vector3.MoveTowards(obj.position, targetXZ, moveSpeed * Time.deltaTime);

                // Shrink slightly as they approach
                obj.localScale = Vector3.Lerp(obj.localScale, Vector3.one * 0.7f, shrinkSpeed * Time.deltaTime);

                // Check Z‑distance only
                float zDiff = Mathf.Abs(obj.position.z - target.position.z);
                if (zDiff <= threshold)
                {
                    StartCoroutine(BeamUpAndDisable(obj.gameObject));
                }
            }

            yield return null;
        }

        IsFinished = true;
        IsSuccessful = true;
    }

    private IEnumerator BeamUpAndDisable(GameObject soldier)
    {
        Transform t = soldier.transform;
        Vector3 startScale = t.localScale;
        Vector3 startPos = t.position;

        // Normalize beam direction to ensure consistent distance
        Vector3 dir = beamDirection.normalized;
        Vector3 endPos = startPos + dir * beamDistance;

        float elapsed = 0f;
        SpriteRenderer sr = soldier.GetComponentInChildren<SpriteRenderer>();
        Color startColor = sr != null ? sr.color : Color.white;

        while (elapsed < beamDuration)
        {
            float progress = elapsed / beamDuration;

            // Move along diagonal beam
            t.position = Vector3.Lerp(startPos, endPos, progress);

            // Shrink to zero
            t.localScale = Vector3.Lerp(startScale, Vector3.zero, progress);

            // Fade out if sprite renderer exists
            if (sr != null)
                sr.color = new Color(startColor.r, startColor.g, startColor.b, Mathf.Lerp(1f, 0f, progress));

            elapsed += Time.deltaTime;
            yield return null;
        }

        soldier.SetActive(false);
    }
}