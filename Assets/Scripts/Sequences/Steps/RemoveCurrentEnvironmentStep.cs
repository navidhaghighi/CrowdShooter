using UnityEngine;

public class RemoveCurrentEnvironmentStep : MonoBehaviour,IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public void Reset()
    {
    }

    public void Run()
    {
        LevelContext.Instance.GetObject<GameObject>("CurrentEnvironment").SetActive(false);
        LevelContext.Instance.UnregisterObject("CurrentEnvironment");
        IsFinished = true;
        IsSuccessful = true;
    }



}
