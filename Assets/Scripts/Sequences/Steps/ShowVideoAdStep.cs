using UnityEngine;

public class ShowVideoAdStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    // static counter shared across all instances
    private static int lossCounter = 0;

    public void Reset()
    {
    }

    public void Run()
    {
        lossCounter++;

        // Only show ad every 3rd loss
        if (lossCounter % 3 == 0)
        {
            VideoAdManager.Instance.TryShowRewardedAd(
                () =>
                {
                    // reward earned
                    Debug.Log("Rewarded ad watched successfully.");
                },
                () =>
                {
                    // ad closed or failed
                    Debug.Log("Rewarded ad closed/failed.");
                    FinishStep();
                }
            );
        }
        else
        {
            // Skip ad, just finish immediately
            FinishStep();
        }
    }

    private void FinishStep()
    {
        IsFinished = true;
        IsSuccessful = true;
    }
}