using UnityEngine;

public class RefreshBannerStep :MonoBehaviour, IGameplayStep
{
    public string bannerControllerIdentifier = "LevelBannerController";
    public bool IsFinished { get; set; }
    public bool IsSuccessful { get; set; }

    public void Reset()
    {
    }

    public void Run()
    {

        try
        {
            LevelContext.Instance.GetObject<LevelBannerController>(bannerControllerIdentifier).UpdateBannerDisplay();

        }
        catch (System.Exception)
        {

        }
        finally {
            IsFinished = true;
            IsSuccessful = true;
        }

    }


}
