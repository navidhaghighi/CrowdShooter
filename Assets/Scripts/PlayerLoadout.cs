using System.Linq;
using UnityEngine;

public class PlayerLoadout : MonoBehaviour
{
    public static PlayerLoadout Instance;

    public HeroData[] equippedHeroes = new HeroData[4];
    public GunData[] equippedGuns;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }


    public int GetPlayerStrength()
    {
        int heroPower = 0;
        foreach (var hero in equippedHeroes)
        {
            heroPower += Mathf.RoundToInt( hero.GetStrength());
        }

        int gunPower = 0;
        foreach (var gun in equippedGuns)
        {
            gunPower += gun.damageBonus * gun.rarityMultiplier;
        }

        return heroPower + gunPower;
    }

    public void SaveLoadout()
    {
        for (int i = 0; i < equippedHeroes.Length; i++)
        {
            if (equippedHeroes[i] != null)
                PlayerPrefs.SetString($"HeroSlot{i}", equippedHeroes[i].heroName);
        }
        PlayerPrefs.Save();
    }


    public void LoadLoadout(HeroData[] allHeroes)
    {
        for (int i = 0; i < equippedHeroes.Length; i++)
        {
            string name = PlayerPrefs.GetString($"HeroSlot{i}", "");
            equippedHeroes[i] = allHeroes.FirstOrDefault(h => h.heroName == name);
        }
    }



}
