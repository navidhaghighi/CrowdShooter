using UnityEngine;

public class BuyHeroManager : MonoBehaviour
{
    public GameObject heroStatsPanel;
    public GameObject buyHeroPanel;
    public HeroData[] heroes;
    public BuyHeroItemUI[] heroUIItems;
    public HeroStatUI strengthStatUI;
    public HeroStatUI armorStatUI;
    public HeroStatUI damageStatUI;
    public LerpAnimation currentHeroesAnimation;
    private HeroData currentSelectedHero;
    public CurrentHeroManager currentHeroManager;
    public LoadoutManager loadoutManager;

    public void OpenBuyHeroPanel()
    {
        currentHeroesAnimation.RunAnimation();
        buyHeroPanel.SetActive(true);
        heroStatsPanel.SetActive(true);
        OnHeroSelected(heroes[0]);
        for (int i = 0; i < heroes.Length; i++)
        {
            heroUIItems[i].Initialize(OnHeroSelected, heroes[i]);
        }
    }


    public void OnHeroSelected(HeroData hero)
    {
        currentSelectedHero = hero;
        Debug.LogWarning("hero selected: " + hero.heroName);    

        heroStatsPanel.SetActive(true);
        strengthStatUI.Initialize(hero.basePower, 1000);
        armorStatUI.Initialize((int)hero.shield, 1000);
        damageStatUI.Initialize((int)hero.attackPower, 1000);
    }

    public void BuyHero()
    {
        int currentCoins = PlayerPrefs.GetInt("CurrentCoins", 0);
        if(currentSelectedHero != null && currentCoins >= currentSelectedHero.cost)
        {
            currentCoins -= currentSelectedHero.cost;
            PlayerPrefs.SetInt("CurrentCoins", currentCoins);
            Debug.Log("Bought hero: " + currentSelectedHero.heroName);
            // Add hero to player's collection (not implemented here)
            currentHeroManager.AddHero(currentSelectedHero);
            loadoutManager.AddEquippedHero(currentSelectedHero.heroDataPath);
        }
        else
        {
            Debug.LogWarning("Not enough coins to buy hero: " + currentSelectedHero?.heroName);
        }
    }
}
