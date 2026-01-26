using UnityEngine;

public class PlaySFXStep : MonoBehaviour, IGameplayStep,IIdentifiableStep
{
    public string sfxID;
    [SerializeField]
    private float volume = 1.0f;
    public bool IsFinished { get;  set; }

    public bool IsSuccessful { get; set; }
    [SerializeField]
    private string stepID;
    public string StepID =>stepID ;

    public void Reset()
    {
    }

    public void Run()
    {
        // Play win sound effect
        SoundManager.Instance.PlaySound(sfxID,transform.position,volume);
        // Mark as finished immediately after playing the sound
        IsFinished = true;
        IsSuccessful = true;

    }

}
