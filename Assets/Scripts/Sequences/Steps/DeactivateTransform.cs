using UnityEngine;

public class DeactivateTransform : MonoBehaviour, IGameplayStep
{
    public string panelName;
    public bool IsFinished { get; set; }

    public bool IsSuccessful { get; set; }

    public void Reset()
    {
    }

    public void Run()
    {

        Transform objectToDeactivate = LevelContext.Instance.GetObject<Transform>(panelName);
        if(objectToDeactivate)
            objectToDeactivate.gameObject.SetActive(false);
        IsFinished = true;
        IsSuccessful = true;
    }
}
