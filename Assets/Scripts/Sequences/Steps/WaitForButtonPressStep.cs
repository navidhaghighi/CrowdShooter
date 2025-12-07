using UnityEngine;

public class WaitForButtonPressStep : MonoBehaviour,IGameplayStep
{
    public bool IsFinished { get; private set; }

    public bool IsSuccessful { get; private set; }


    public void ButtonPressed()
    {
        IsFinished = true;
        IsSuccessful= true;
        LevelContext.Instance.UnregisterObject(ContextObjectKeys.continueButtonKey);
    }

    public void Reset()
    {
    }

    public void Run()
    {
        //do nothing , wait for next button to be pressed, we can do something later , flash Next button or some UI effect.
        LevelContext.Instance.RegisterObject(ContextObjectKeys.continueButtonKey, this);
    }

   
}
