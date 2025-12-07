using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class DisableObjectsAtTargetStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }

    private List<Transform> objectsToCheck = new List<Transform>();
    [SerializeField] private string targetKey;
    private Transform target;
    [SerializeField] private float threshold = 1.0f; // Z distance threshold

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

        StartCoroutine(CheckAndDisable());
    }

    private IEnumerator CheckAndDisable()
    {
        yield return new WaitUntil(() =>
        {
            foreach (var obj in objectsToCheck)
            {
                if (obj == null) continue;

                // ✅ Only check Z axis difference
                float zDiff = Mathf.Abs(obj.position.z - target.position.z);
                if (zDiff <= threshold)
                {
                    obj.gameObject.SetActive(false);
                }
            }

            // Finish when all objects are disabled
            foreach (var obj in objectsToCheck)
            {
                if (obj != null && obj.gameObject.activeSelf)
                    return false;
            }
            return true;
        });

        IsFinished = true;
        IsSuccessful = true;
    }
}