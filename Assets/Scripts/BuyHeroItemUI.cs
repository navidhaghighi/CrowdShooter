using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuyHeroItemUI : MonoBehaviour
{
    private HeroData heroData;
    private Action<HeroData> onSelected;
    public Text heroCostLabel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void Initialize(Action<HeroData> onSelected,HeroData heroData)
    {
        this.heroData = heroData;
        this.onSelected = onSelected;
        heroCostLabel.text = heroData.cost.ToString();
    }
    public void SelectHero()
    {
        onSelected?.Invoke(heroData);
    }

}
