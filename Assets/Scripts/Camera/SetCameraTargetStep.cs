using Unity.Cinemachine;
using UnityEngine;

public class SetCameraTargetStep : MonoBehaviour,IGameplayStep
{
    public bool IsFinished { get; set; }

    public bool IsSuccessful { get;      set; }
    [SerializeField]
    private bool lookAtTarget = false;
    [SerializeField]
    private bool followTarget = false;
    [SerializeField]
    private string cameraKey;
    [SerializeField]
    private string targetKey;

    public void Reset()
    {
    }

    public void Run()
    {
        if(lookAtTarget)
            LevelContext.Instance.GetObject<CinemachineCamera>(cameraKey).LookAt  = LevelContext.Instance.GetObject<Transform>(targetKey);
        if(followTarget)
            LevelContext.Instance.GetObject<CinemachineCamera>(cameraKey).Follow = LevelContext.Instance.GetObject<Transform>(targetKey);
        IsSuccessful = true;
        IsFinished = true;
    }


}
