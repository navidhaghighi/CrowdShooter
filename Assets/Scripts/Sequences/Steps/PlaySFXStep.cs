using UnityEngine;

public class PlaySFXStep : MonoBehaviour, IGameplayStep
{
    public string sfxID;
    public bool IsFinished { get; private set; }

    public bool IsSuccessful { get; private set; }


    public void Reset()
    {
    }

    public void Run()
    {
        IsFinished = false;
        IsSuccessful = true;
        // Play win sound effect
        SoundManager.Instance.PlaySound(sfxID,transform.position);
        // Mark as finished immediately after playing the sound
        IsFinished = true;
    }

}
