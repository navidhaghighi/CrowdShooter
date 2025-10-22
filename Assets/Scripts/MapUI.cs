using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MapUI : MonoBehaviour
{
    public LoadoutManager loadoutManager;   
    public static MapUI Instance;

    public GameObject panel;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI enemyPowerText;
    public TextMeshProUGUI playerPowerText;
    public Slider enemyPowerSlider;
    public Slider playerPowerSlider;
    public CurrentHeroManager currentHeroManager;
    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
        enemyPowerSlider.maxValue = 2000f; 
        playerPowerSlider.maxValue = 2000f; 
    }

    public void ShowNodeInfo(string nodeName, int enemyPower)
    {
        nameText.text = nodeName;
        enemyPowerText.text = $"{enemyPower}";
        enemyPowerSlider.value = enemyPower;
        playerPowerSlider.value = loadoutManager.GetPlayerStrength();
        playerPowerText.text = $"{loadoutManager.GetPlayerStrength()}";
        panel.SetActive(true);
        currentHeroManager.InitializeHeroes(loadoutManager.equippedHeroes);

    }

    public void HidePanel()
    {
        panel.SetActive(false);
    }
}
