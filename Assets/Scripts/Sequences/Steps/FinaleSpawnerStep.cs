using UnityEngine;

public class FinaleBarrierSpawner : MonoBehaviour, IGameplayStep
{
    [SerializeField] private GameObject barrierPrefab;
    [SerializeField] private Vector3 spawnOffset = Vector3.zero;
    [SerializeField] private Vector3 spawnRotationEuler = Vector3.zero;

    [SerializeField] private GateEffectInfo gateInfo; // can be ObstaclesGateInfo or CompositeGateInfo

    private Transform startPoint;
    private Transform endPoint;
    private GameObject barrierParent;

    private bool isFinished;
    private bool isSuccessful;

    public bool IsFinished => isFinished;
    public bool IsSuccessful => isSuccessful;

    public void Run()
    {
        startPoint = LevelContext.Instance.GetObject<Transform>(ContextObjectKeys.finaleStartPoint);
        endPoint = LevelContext.Instance.GetObject<Transform>(ContextObjectKeys.finaleEndPoint);

        Reset();
        SpawnBarriers();
        isFinished = true;
        isSuccessful = true;
    }

    public void Reset()
    {
        if (barrierParent != null)
        {
            Destroy(barrierParent);
            LevelContext.Instance.UnregisterObject(ContextObjectKeys.finaleBarrierParent);
        }

        isFinished = false;
        isSuccessful = false;
    }

    private void SpawnBarriers()
    {
        ObstaclesGateInfo obstacleGatesInfo = ResolveObstaclesInfo(gateInfo);

        if (barrierPrefab == null || startPoint == null || endPoint == null || obstacleGatesInfo == null)
        {
            Debug.LogError("FinaleBarrierSpawner: Missing prefab, points, or gate info!");
            isSuccessful = false;
            return;
        }

        barrierParent = new GameObject("FinaleBarriers");
        barrierParent.transform.SetParent(transform);
        LevelContext.Instance.RegisterObject(ContextObjectKeys.finaleBarrierParent, barrierParent.transform);

        int rows = obstacleGatesInfo.rows;
        int columns = obstacleGatesInfo.columns;
        float columnSpacing = obstacleGatesInfo.columnSpacing;

        Vector3 totalDistance = endPoint.position - startPoint.position;
        Vector3 rowStep = totalDistance / Mathf.Max(rows, 1);

        Vector3 direction = totalDistance.normalized;
        Vector3 perpendicular = Vector3.Cross(direction, Vector3.up).normalized;
        Quaternion spawnRotation = Quaternion.Euler(spawnRotationEuler);

        for (int r = 0; r < rows; r++)
        {
            Vector3 rowBase = startPoint.position + rowStep * r;
            int rowHits = Mathf.RoundToInt(obstacleGatesInfo.baseRequiredHits * Mathf.Pow(obstacleGatesInfo.rowMultiplier, r));

            for (int c = 0; c < columns; c++)
            {
                Vector3 spawnPos = rowBase + perpendicular * (c * columnSpacing) + spawnOffset;
                GameObject gateObj = Instantiate(barrierPrefab, spawnPos, spawnRotation, barrierParent.transform);
                Gate gate = gateObj.GetComponent<Gate>();

                // Instead of creating a new SO, pass the original gateInfo (could be composite)
                gate.Initialize(gateInfo);
            }
        }
    }

    private ObstaclesGateInfo ResolveObstaclesInfo(GateEffectInfo info)
    {
        if (info is ObstaclesGateInfo single)
            return single;

        if (info is CompositeGateInfo composite)
        {
            foreach (var subInfo in composite.infos)
            {
                if (subInfo is ObstaclesGateInfo obstacles)
                    return obstacles;
            }
        }

        return null;
    }
}