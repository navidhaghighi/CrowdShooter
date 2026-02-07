using RTLTMPro;
using TMPro;
using UnityEngine;

public class CurrentCoinsLabel : MonoBehaviour,ICoinTotalChangedReaction
{
    [SerializeField]
    private RTLTextMeshPro coinLabel;

    public void OnCoinTotalChanged(int newTotal)
    {
        coinLabel.text = FormatCoins(newTotal);
    }

    private string FormatCoins(int value)
    {
        if (value >= 1_000_000)
        {
            // show two decimals for millions
            return (value / 1_000_000f).ToString("F2") + "M";
        }
        else if (value >= 100_000)
        {
            // show two decimals for hundred-thousands
            return (value / 1_000f).ToString("F2") + "K";
        }
        else
        {
            return value.ToString();
        }
    }


}
