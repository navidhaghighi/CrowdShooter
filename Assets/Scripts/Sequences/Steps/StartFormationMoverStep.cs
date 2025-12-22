using UnityEngine;

public class StartFormationMoverStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }

    public bool IsSuccessful { get; set; }

    public void Reset()
    {
    }

    public void Run()
    {
        LevelContext.Instance.GetObject<FormationMover>(ContextObjectKeys.formationMoverKey).StartMoving();
        IsFinished = true;
        IsSuccessful= true;
    }
}
