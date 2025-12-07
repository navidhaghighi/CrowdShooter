using UnityEngine;

public class StartFormationMoverStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; private set; }

    public bool IsSuccessful { get; private set; }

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
