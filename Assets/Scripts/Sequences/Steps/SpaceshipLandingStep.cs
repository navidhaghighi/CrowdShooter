using System.Collections;
using UnityEngine;

public class SpaceshipLandingStep : MonoBehaviour, IGameplayStep,IIdentifiableStep
{
    public bool IsFinished { get;  set; }
    public bool IsSuccessful { get;  set; }
    private string stepID = "SpaceshipLanding";
    public string StepID => stepID;

    private SpaceshipLandingController landingController;
    private Transform landingTarget;

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }

    public void Run()
    {
        Reset();



        // Start monitoring
        StartCoroutine(CheckLandingComplete());

    }

    private IEnumerator CheckLandingComplete()
    {
        yield return new WaitForSeconds(0.1f); // wait a frame
                                               // ✅ Get spaceship and landing target from LevelContext
        landingController = LevelContext.Instance.GetObject<SpaceshipLandingController>("Spaceship");
        landingTarget = LevelContext.Instance.GetObject<Transform>("ISSLandingPoint");

        if (landingController == null || landingTarget == null)
        {
            Debug.LogError("SpaceshipLandingStep: Missing landingController or landingTarget!");
            IsFinished = true;
            IsSuccessful = false;
            yield break;
        }

        // Trigger landing
        landingController.BeginLanding();
        // Wait until the controller reports landed
        yield return new WaitUntil(() => landingController != null && landingController.HasLanded);
        IsFinished = true;
        IsSuccessful = true;

        Debug.Log("SpaceshipLandingStep: Landing complete!");
    }
}