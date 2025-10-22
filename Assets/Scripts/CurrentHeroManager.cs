using UnityEngine;

public class CurrentHeroManager : MonoBehaviour
{

    public HeroItemUI[] heroItemsUI;

    public void InitializeHeroes(HeroData[] heroes)
    {
        for (int i = 0; i < heroes.Length; i++)
        {
            heroItemsUI[i].Initialize(heroes[i].iconTexture);
        }
    }

    public void AddHero(HeroData hero)
    {
        foreach (var heroItem in heroItemsUI)
        {
            if(heroItem.IsInitialized()==false)
                {
                heroItem.Initialize(hero.iconTexture);
                break;
            }
        }
    }

}
