using System.Collections;
using UnityEngine;

public class BossClimbStep : MonoBehaviour, IGameplayStep
{
    [Header("Boss Setup")]
    [SerializeField] private GameObject bossPrefab;       // prefab reference
    [SerializeField] private Transform spawnPoint;        // where boss starts climbing
    [SerializeField] private Transform climbTargetPoint;  // top of ledge

    private GameObject bossInstance;
    private Animator bossAnimator;

    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }

    public void Run()
    {
        spawnPoint = LevelContext.Instance.GetObject<Transform>(ContextObjectKeys.bossSpawnPointKey);
        climbTargetPoint = LevelContext.Instance.GetObject<Transform>(ContextObjectKeys.bossClimbPointKey);
        if (bossPrefab == null || spawnPoint == null || climbTargetPoint == null)
        {
            Debug.LogError("BossClimbStep: Missing references!");
            IsSuccessful = false;
            IsFinished = true;
            return;
        }

        // ✅ Instantiate boss
        bossInstance = Instantiate(bossPrefab, spawnPoint.position, spawnPoint.rotation);
        LevelContext.Instance.RegisterObject("Boss", bossInstance.GetComponent<BossController>());
        bossAnimator = bossInstance.GetComponent<Animator>();

        // ✅ Trigger climb animation
        if (bossAnimator != null)
            bossAnimator.SetTrigger("Climb");

        // ✅ Start coroutine to move boss up ledge
        StartCoroutine(ClimbRoutine());
    }

    private IEnumerator ClimbRoutine()
    {
        float duration = 2f; // tweak climb time
        float elapsed = 0f;

        Vector3 start = spawnPoint.position;
        Vector3 end = climbTargetPoint.position;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            bossInstance.transform.position = Vector3.Lerp(start, end, t);

            yield return null;
        }

        // ✅ Reached top
        IsSuccessful = true;
        IsFinished = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
        bossInstance = null;
        bossAnimator = null;
    }
}
