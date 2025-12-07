using UnityEngine;

public class LevelCompleteVFX : MonoBehaviour,ILevelEvents
{
    public ParticleSystem winParticle;
    public void OnLevelFailed(LevelData level)
    {
    }

    public void OnLevelStarted(LevelData level)
    {
    }

    public void OnLevelWon(LevelData level)
    {
        winParticle.gameObject.SetActive(true);
        winParticle.Play();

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
