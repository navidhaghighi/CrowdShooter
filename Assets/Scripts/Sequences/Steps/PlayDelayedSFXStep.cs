using System.Collections;
using UnityEngine;

public class PlayDelayedSFXStep : MonoBehaviour,IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }
    [SerializeField]
    private string soundName;
    [SerializeField]
    private float delayBeforePlay = 0.5f;
    [SerializeField]    
    private float delayAfterPlay = 0.5f;

    public void Reset()
    {
    }

    public void Run()
    {
        if(string.IsNullOrEmpty(soundName))
        {
            IsFinished = true;
            IsSuccessful = true;
            Debug.LogError("cannot play sfx, soundname is null or empty");
            return;
        }
        StartCoroutine(PlaySoundRoutine());
    }
    private IEnumerator PlaySoundRoutine()
    {
        yield return new WaitForSeconds(delayBeforePlay);
        SoundManager.Instance.PlaySound(soundName, transform.position);
        yield return new WaitForSeconds(delayAfterPlay);
        IsFinished = true;
        IsSuccessful = true;
    }

}
