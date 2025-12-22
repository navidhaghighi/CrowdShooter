using UnityEngine;

public class LevelFailedStep : IGameplayStep
{
    private GameObject failDialog;
    [SerializeField]
    private string failDialogKey = "FailDialog";
    public bool IsFinished {get;set ;}
    public bool IsSuccessful { get; set; }

    public void Run()
    {
        // Try to find the fail dialog from LevelContext
        if (LevelContext.Instance.GetObject<Transform>(failDialogKey)!=null)
        {
            failDialog.SetActive(true);
            IsFinished = true;
            IsSuccessful = true;
        }
        else
        {
            Debug.LogWarning("LevelFailedStep: FailDialog not found in LevelContext.");
            IsFinished = true;
            IsSuccessful = false;
        }
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
        failDialog = null;
    }
}