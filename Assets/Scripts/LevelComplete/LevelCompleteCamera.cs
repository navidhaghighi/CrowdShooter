using Unity.Cinemachine;
using UnityEngine;

public class LevelEventsCamera : MonoBehaviour, ILevelEvents
{
    public CinemachineCamera victoryCam;
    public CinemachineCamera gameCam;

    public void OnLevelWon(LevelData level)
    {
        victoryCam.Priority = 20; // higher than gameplay cam
    }

    public void OnLevelFailed(LevelData level)
    {
        victoryCam.Priority = 20;
    }

    public void OnLevelStarted(LevelData level)
    {
    }

    public void OnStartSequenceEnded()
    {

    }

    public void OnStartSequenceBegan()
    {
        gameCam.Priority = 20;
    }
}
