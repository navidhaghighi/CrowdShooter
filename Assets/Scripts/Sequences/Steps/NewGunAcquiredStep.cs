using UnityEngine;

public class NewGunAcquiredStep : MonoBehaviour, IGameplayStep,IIdentifiableStep
{
    [SerializeField]
    private string stepID = "NewGunAcquiredStep";
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public string StepID => stepID;

    private NewGunAcquiredPanel panelController;
    [SerializeField] private string newGunPanelKey = "NewGunAcquiredPanel";

    [Header("Gun To Show")]
    [SerializeField] private GunController.GunType gunTypeToShow = GunController.GunType.Shotgun;

    private void Awake()
    {
        panelController = LevelContext.Instance.GetObject<NewGunAcquiredPanel>(newGunPanelKey);
    }

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }

    public void Run()
    {
        if (IsFinished || IsSuccessful)
            return;
        Reset();
        if (panelController != null)
        {
            panelController.ShowPanel(gunTypeToShow);
            IsSuccessful = true;
        }
        else
        {
            Debug.LogError("NewGunAcquiredStep: No NewGunAcquiredPanel found in scene!");
            IsSuccessful = false;
        }

        IsFinished = true;
    }
}