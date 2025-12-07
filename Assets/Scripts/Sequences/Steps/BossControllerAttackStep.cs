using UnityEngine;

public class BossControllerAttackStep : MonoBehaviour, IGameplayStep
{
    private BossController boss;
    public bool IsFinished { get; private set; }

    public bool IsSuccessful { get; private set; }

    public void Reset()
    {
    }

    public void Run()
    {   
        boss = LevelContext.Instance.GetObject<BossController>("Boss");
        StartCoroutine( boss.AttackRoutine());
        boss.RegisterDieAction(OnBossDied);
    }
    private void OnBossDied()
    {
        IsFinished = true;
        IsSuccessful = true;
    }


}
