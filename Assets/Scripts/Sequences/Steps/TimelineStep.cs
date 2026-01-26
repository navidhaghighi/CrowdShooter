using UnityEngine;
using UnityEngine.Playables; // Needed for Timeline
using System;

public class TimelineStep : MonoBehaviour, IGameplayStep,IIdentifiableStep
{
    private PlayableDirector director;

    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }
    [SerializeField]
    private string stepId;
    [HideInInspector]
    public string StepID => stepId;

    private bool isRunning = false;
    [SerializeField]

    private string directorKey = "PlayableDirector";

    public void Run()
    {
        director =  LevelContext.Instance.GetObject<PlayableDirector>(directorKey);
        if (director == null)
        {
            Debug.LogWarning("TimelineStep: No PlayableDirector assigned!");
            IsFinished = true;
            IsSuccessful = false;
            return;
        }

        Reset();

        // Subscribe to timeline finished event
        director.stopped += OnTimelineStopped;

        // Play timeline
        director.Play();
        isRunning = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
        isRunning = false;
    }

    private void OnTimelineStopped(PlayableDirector d)
    {
        if (d == director && isRunning)
        {
            IsFinished = true;
            IsSuccessful = true; // You can add custom success logic here
            isRunning = false;

            // Unsubscribe to avoid memory leaks
            director.stopped -= OnTimelineStopped;

            Debug.Log("TimelineStep: Timeline finished successfully!");
        }
    }
}