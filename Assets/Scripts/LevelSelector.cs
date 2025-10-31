using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelector : MonoBehaviour
{


    [Header("Map Nodes")]
    [SerializeField] private List<MapNode> mapNodes; // Assigned in Inspector

    public CutsceneManager cutsceneManager; // Assigned in Inspector    

    private void Start()
    {
        // Register map nodes with LevelProgressionManager
        if (mapNodes != null && mapNodes.Count > 0)
        {
            LevelProgressionManager.Instance.RegisterMapNodes(mapNodes);
            MapHeroController.Instance.PositionHeroesAt(
                mapNodes.FirstOrDefault(node => node.levelData == LevelProgressionManager.Instance.CurrentLevel)
            );
            if(LevelProgressionManager.Instance.CurrentLevel.mainMenuCutscene!= null)
            {
                cutsceneManager.PlayCutscene(LevelProgressionManager.Instance.CurrentLevel.mainMenuCutscene);
            }
        }
    }

    public void Play()
    {
        MapHeroController.Instance.SendHeroesTo(
            mapNodes.FirstOrDefault(node => node.levelData == LevelProgressionManager.Instance.CurrentLevel),
            OnHeroesReachedDestination
        );

    }

    public void OnHeroesReachedDestination()
    {
        string selectedZone = GameStateManager.Instance.selectedZoneName;
        int power = GameStateManager.Instance.selectedEnemyPower;

        GameStateManager.Instance.SetSelectedZone(selectedZone, power);
        PlayerLoadout.Instance.SaveLoadout();

        LoadLevel(selectedZone);
    }

    private void LoadLevel(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
