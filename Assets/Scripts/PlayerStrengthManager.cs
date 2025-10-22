using UnityEngine;

public class PlayerStrengthManager : MonoBehaviour
{
    [Header("Player Strength Settings")]
    public int basePower = 50;         // Default strength
    public int gearBonus = 20;         // From equipped items
    public int squadSize = 3;          // Number of active units

    public int GetPlayerStrength()
    {
        return (basePower + gearBonus) * squadSize;
    }
}
