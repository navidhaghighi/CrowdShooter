using System.Collections;
using UnityEngine;

public class WaitForTimeStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    [SerializeField]
    private float delay = 0.1f;

    public void Reset()
    {
    }

    public void Run()
    {
        StartCoroutine(WaitRoutine());
    }

    private IEnumerator WaitRoutine()
    {
        yield return new WaitForSeconds(delay);
        IsFinished = true;
        IsSuccessful = true;
    }
}
