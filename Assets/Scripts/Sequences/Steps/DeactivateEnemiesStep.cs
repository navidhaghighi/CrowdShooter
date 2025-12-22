using UnityEngine;

public class DeactivateEnemiesStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public void Reset()
    {
    }

    public void Run()
    {
        EnemyManager.Instance.RemoveAllEnemies();
        IsFinished = true;
        IsSuccessful = true;
    }
}
