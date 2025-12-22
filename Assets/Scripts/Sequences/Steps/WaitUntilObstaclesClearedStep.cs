using System;
using System.Collections;
using UnityEngine;

public class WaitUntilTargetsClearedStep : MonoBehaviour, IGameplayStep
{

    public bool IsFinished { get; set; }
    public bool IsSuccessful { get;  set; }

    public void Run()
    {
        StartCoroutine(CheckTargetsCleared());

    }

    private IEnumerator CheckTargetsCleared()
    {
        yield return new WaitForSeconds(2f);
        yield return new WaitUntil(()=> TargetingSystem2D.HasActiveTargets() == false);
        IsFinished = true;
        IsSuccessful = true;
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }
}
