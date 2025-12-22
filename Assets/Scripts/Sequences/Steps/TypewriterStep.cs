using UnityEngine;

public class TypewriterStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    [SerializeField] private string message = "Destroy hostile enemies!";
    private Typewriter typewriter;
    [SerializeField] private string typewriterKey;

    public void Run()
    {
        IsFinished = false;
        IsSuccessful = false;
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