using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public TextMeshProUGUI heroCountText;
    public TextMeshProUGUI soldierCountText;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    public void UpdateTroopCount(int heroes, int visualSoldiers, int totalSimulatedSoldiers)
    {
        heroCountText.text = $"Heroes: {heroes}";
        soldierCountText.text = $"Soldiers: {totalSimulatedSoldiers}";

        Debug.Log($"[UIManager] Updated troop count: {heroes} heroes, {visualSoldiers} visual soldiers, {totalSimulatedSoldiers} total soldiers");
    }
}
