using UnityEngine;

public class LevelCompleteSFX : MonoBehaviour, ILevelEvents
{
    public void OnLevelFailed(LevelData level)
    {
    }

    public void OnLevelStarted(LevelData level)
    {
        throw new System.NotImplementedException();
    }

    public void OnLevelWon(LevelData level)
    {

    }

    public void OnStartSequenceBegan()
    {
        throw new System.NotImplementedException();
    }

    public void OnStartSequenceEnded()
    {
        throw new System.NotImplementedException();
    }
}
