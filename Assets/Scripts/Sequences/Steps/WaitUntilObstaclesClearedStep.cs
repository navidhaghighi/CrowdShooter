using System;
using System.Collections;
using UnityEngine;

public class WaitUntilTargetsClearedStep : MonoBehaviour, IGameplayStep
{

    public bool IsFinished { get; private set; }
    public bool IsSuccessful { get; private set; }

    public void Run()
    {
        StartCoroutine(CheckTargetsCleared());

    }

    private IEnumerator CheckTargetsCleared()
    {
        yield return new WaitUntil(()=> TargetingSystem2D.HasActiveTargets());
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}
