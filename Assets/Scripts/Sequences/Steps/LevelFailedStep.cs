using UnityEngine;

public class LevelFailedStep : IGameplayStep
{
    private bool isFinished;
    private bool isSuccessful;
    private GameObject failDialog;
    [SerializeField]
    private string failDialogKey = "FailDialog";
    public bool IsFinished => isFinished;
    public bool IsSuccessful => isSuccessful;

    public void Run()
    {
        // Try to find the fail dialog from LevelContext
        if (LevelContext.Instance.GetObject<Transform>(failDialogKey)!=null)
        {
            failDialog.SetActive(true);
            isFinished = true;
            isSuccessful = true;
        }
        else
        {
            Debug.LogWarning("LevelFailedStep: FailDialog not found in LevelContext.");
            isFinished = true;
            isSuccessful = false;
        }
    }

    public void Reset()
    {
        isFinished = false;
        isSuccessful = false;
        failDialog = null;
    }
}