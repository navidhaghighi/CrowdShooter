using UnityEngine;

public class WinPanelUI : MonoBehaviour
{
    private string buttonKey = "NextButton";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void Next()
    {
        LevelContext.Instance.GetObject<WaitForButtonPressStep>(buttonKey).ButtonPressed();
    }
}
