using UnityEngine;

public class ScreenFlashStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }

    public bool IsSuccessful { get; set; }

    public void Reset()
    {
    }

    public void Run()
    {
        LevelContext.Instance.GetObject<ScreenFlash>(ContextObjectKeys.flashOverlay).StartFlash();
        IsFinished = true;
        IsSuccessful = true;
    }
}
