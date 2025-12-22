using UnityEngine;
using UnityEngine.Playables; // Needed for Timeline
using System;

public class TimelineStep : MonoBehaviour, IGameplayStep
{
    private PlayableDirector director;

    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    private bool isRunning = false;

    public void Run()
    {
        director =  LevelContext.Instance.GetObject<PlayableDirector>("PlayableDirector");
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