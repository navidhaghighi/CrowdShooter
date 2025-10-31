using UnityEngine;
public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    private int currentStep = 0;

    private void Awake()
    {
        Instance = this;
    }

    public void AdvanceStep()
    {
        currentStep++;
        switch (currentStep)
        {
            default:
                break;
                /*
                case 1:
                    MapUI.Instance.HighlightMarker();
                    break;
                case 2:
                    MapUI.Instance.ShowHeroSelection();
                    break;
                case 3:
                    MapHeroController.Instance.SendHeroesTo(CurrentNode);
                    break;
                case 4:
                    SceneManager.LoadScene("FightScene");
                    break;
                */
        }
    }
}
