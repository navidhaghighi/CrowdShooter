using UnityEngine;

public class StopFormationMovementStep : MonoBehaviour,IGameplayStep
{
    public bool IsFinished { get; set; }

    public bool IsSuccessful { get; set; }

    public void Reset()
    {
    }

    public void Run()
    {
        LevelContext.Instance.GetObject<FormationMover>(ContextObjectKeys.formationMoverKey).StopMoving();
        IsFinished = true;
        IsSuccessful = true;
    }
}
