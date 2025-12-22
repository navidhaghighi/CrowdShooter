using UnityEngine;

public class DeactivateGatesStep : MonoBehaviour, IGameplayStep
{
    [SerializeField] private string gateManagerKey = ContextObjectKeys.gateManagerKey;

    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public void Run()
    {
        var gateManager = LevelContext.Instance.GetObject<GateManager>(gateManagerKey);
        if (gateManager == null)
        {
            Debug.LogWarning("DeactivateGatesStep: GateManager not found!");
            IsSuccessful = false;
            IsFinished = true;
            return;
        }

        gateManager.DeleteAllGates();

        IsSuccessful = true;
        IsFinished = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}
