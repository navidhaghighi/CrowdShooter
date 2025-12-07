using UnityEngine;

public class ActivateUIPanelStep : MonoBehaviour, IGameplayStep
{
    public string panelName;
    public bool IsFinished { get; private set; }

    public bool IsSuccessful { get; private set; }

    public void Reset()
    {
    }

    public void Run()
    {
        LevelContext.Instance.GetObject<RectTransform>(panelName).gameObject.SetActive(true);
        IsFinished = true;
        IsSuccessful = true;
    }
}
