using System.Diagnostics;
using UnityEngine;

public class TypewriterStep : MonoBehaviour, IGameplayStep,IIdentifiableStep
{

    private bool isFinished;
    private bool isSuccessful;

    public bool IsFinished
    {
        get => isFinished;
        set
        {
            isFinished = value;
            LogPropertyChange(nameof(IsFinished), value);
        }
    }

    public bool IsSuccessful
    {
        get => isSuccessful;
        set
        {
            isSuccessful = value;
            LogPropertyChange(nameof(IsSuccessful), value);
        }
    }


    private void LogPropertyChange(string propertyName, object newValue)
    {
        // Capture stack trace (skip this frame so you see caller)
        var trace = new StackTrace(1, true);
        UnityEngine.Debug.Log(
            $"[{GetType().Name}] {propertyName} set to {newValue}\n" +
            $"StackTrace:\n{trace}"
        );
    }


    [SerializeField]
    private string stepId;
    public string StepID => stepId;

    [SerializeField] private string message = "Destroy hostile enemies!";
    private Typewriter typewriter;
    [SerializeField] private string typewriterKey;

    public void Run()
    {
        typewriter = LevelContext.Instance.GetObject<Typewriter>(typewriterKey);

        typewriter.ShowMessage(message);

        // Since the typewriter handles its own timing, we mark success immediately.
        IsFinished = true;
        IsSuccessful = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}