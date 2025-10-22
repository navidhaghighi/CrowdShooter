using UnityEngine;
using UnityEngine.UI;

public class CurrentCoinsLabel : MonoBehaviour
{
    public Text currentCoinsLabel;

    private void Start()
    {
        UpdateCoins();
    }

    void UpdateCoins()
    {
        currentCoinsLabel.text = PlayerPrefs.GetInt("CurrentCoins", 0).ToString();

    }
}
