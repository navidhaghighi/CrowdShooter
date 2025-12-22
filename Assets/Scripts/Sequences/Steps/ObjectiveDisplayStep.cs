using UnityEngine;

public class ObjectiveDisplayStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    [SerializeField] private string objectiveMessage = "Destroy hostile enemies";
    [SerializeField] private string objectiveManagerKey = "ObjectiveManager";

    public void Run()
    {

        LevelContext.Instance.GetObject<ObjectiveManager>(objectiveManagerKey).ShowObjective(objectiveMessage);

        IsFinished = true;
        IsSuccessful = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}