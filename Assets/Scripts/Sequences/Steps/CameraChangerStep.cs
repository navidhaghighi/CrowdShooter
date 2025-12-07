
using Unity.Cinemachine;
using UnityEngine;

public class CameraChangerStep : MonoBehaviour, IGameplayStep
{
    [SerializeField] private string cameraKey; // identifier in LevelContext
    private static int nextPriority = 4; // starting priority


    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }

    public void Run()
    {
        var targetCam = LevelContext.Instance.GetObject<CinemachineCamera>(cameraKey);
        if (targetCam == null)
        {
            Debug.LogWarning($"CameraChangerStep: No Cinemachine camera found for key {cameraKey}");
            IsSuccessful = false;
            IsFinished = true;
            return;
        }

        // ✅ Assign and increment static priority
        targetCam.Priority = nextPriority++;
        StartCoroutine(WaitForActivation(targetCam));
    }


    private System.Collections.IEnumerator WaitForActivation(CinemachineCamera targetCam)
    {
        var brain = Camera.main.GetComponent<CinemachineBrain>();
            while ((Object)brain.ActiveVirtualCamera != (Object)targetCam)
            yield return null;

        IsSuccessful = true;
        IsFinished = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}
