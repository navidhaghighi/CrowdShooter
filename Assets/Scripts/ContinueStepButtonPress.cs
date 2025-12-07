using UnityEngine;

public class ContinueStepButtonPress : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void OnButtonPress()
    {
        LevelContext.Instance.GetObject<WaitForButtonPressStep>(ContextObjectKeys.continueButtonKey).ButtonPressed();
    }
}
