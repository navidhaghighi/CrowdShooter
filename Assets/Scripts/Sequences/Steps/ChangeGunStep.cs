using UnityEngine;

/// <summary>
/// A gameplay step that changes the player's gun using GunController.
/// </summary>
public class ChangeGunStep : MonoBehaviour, IGameplayStep
{
    public bool IsFinished { get;    set; }
    public bool IsSuccessful { get; set; }
    
    [Header("Gun Settings")]
    [SerializeField] private GunController.GunType gunToChangeTo = GunController.GunType.Shotgun;

    public void Reset()
    {
        IsFinished = false;
        IsSuccessful = false;
    }

    public void Run()
    {
        Reset();

        if (GunController.Instance != null)
        {
            GunController.Instance.SetDefaultGun(gunToChangeTo);
            Debug.Log($"ChangeGunStep: Changed gun to {gunToChangeTo}");

            IsSuccessful = true;
        }
        else
        {
            Debug.LogError("ChangeGunStep: No GunController instance found!");
            IsSuccessful = false;
        }

        IsFinished = true;
    }
}