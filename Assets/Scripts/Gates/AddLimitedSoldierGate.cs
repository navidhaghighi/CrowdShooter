using TMPro;
using UnityEngine;

public class AddLimitedSoldierGate : Gate
{
    public TextMeshProUGUI soldierCountText;

    public void SetSoldierCount(int count)
    {
        if (soldierCountText != null)
            soldierCountText.text = count.ToString();
    }
}
