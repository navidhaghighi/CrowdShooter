using UnityEngine;

public class ProgressionManager : MonoBehaviour, IEnemyEvents
{
    public int coins;
    public void OnEnemyKilled(EnemyController enemy)
    {
        coins += enemy.GetCoinsForKill();
    }

    public void OnGateActivated(Gate gate)
    {
        
    }

    public void OnSoldierGained(int count)
    {

    }
}
