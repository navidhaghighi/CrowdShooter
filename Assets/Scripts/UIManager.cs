using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Troop Count UI")]
    public TextMeshProUGUI heroCountText;
    public TextMeshProUGUI soldierCountText;

    [Header("Explosion Badge UI")]
    [SerializeField] private GameObject explosionBadgePrefab;
    [SerializeField] private Transform badgeParent; // e.g. a Screen Space Canvas panel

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

    // ✅ New method for explosion feedback
    public void ShowExplosionBadge(ExplosionFeedbackData data)
    {
        var badge = Instantiate(explosionBadgePrefab, badgeParent);
        badge.GetComponent<ExplosionUIBadge>().Setup(data);

        Debug.Log($"[UIManager] Explosion badge shown: {data.enemiesKilled} enemies, +{data.soldiersGained} soldiers");
    }
}
