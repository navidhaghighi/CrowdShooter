using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LoadoutManager : MonoBehaviour
{
    public static LoadoutManager Instance;
    //hero data scriptable object paths
    public string[] defaultHeroPaths = { "Combat/Heroes/Defaults/DefaultHero" };
    //gun data scriptable object paths
    public string[] defaultGunPaths = { "Combat/Guns/Defaults/DefaultGun" };

    public HeroData[] equippedHeroes;
    public GunData[] equippedGuns;

    void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadEquippedHeroes();
        LoadEquippedGuns();
    }

    void LoadEquippedHeroes()
    {
        string savedHeroKeys = PlayerPrefs.GetString("EquippedHeroes", "");

        // If no heroes are saved, save default ones
        if (string.IsNullOrEmpty(savedHeroKeys))
        {
            savedHeroKeys = string.Join(",", defaultHeroPaths);
            PlayerPrefs.SetString("EquippedHeroes", savedHeroKeys);
            PlayerPrefs.Save();
        }

        string[] heroKeys = savedHeroKeys.Split(',');
        equippedHeroes = new HeroData[heroKeys.Length];

        for (int i = 0; i < heroKeys.Length; i++)
        {
            equippedHeroes[i] = Resources.Load<HeroData>(heroKeys[i]);
        }
    }

    public void AddEquippedHero(string newHeroPath)
    {
        // Load existing hero keys
        string savedHeroKeys = PlayerPrefs.GetString("EquippedHeroes", "");
        List<string> heroList = string.IsNullOrEmpty(savedHeroKeys)
            ? new List<string>(defaultHeroPaths)
            : savedHeroKeys.Split(',').ToList();

        // Avoid duplicates
        if (!heroList.Contains(newHeroPath))
        {
            heroList.Add(newHeroPath);
            string updatedKeys = string.Join(",", heroList);
            PlayerPrefs.SetString("EquippedHeroes", updatedKeys);
            PlayerPrefs.Save();
            Debug.Log($"Hero added: {newHeroPath}");
        }
        else
        {
            Debug.Log($"Hero already equipped: {newHeroPath}");
        }

        // Equip all heroes from updated list
        equippedHeroes = new HeroData[heroList.Count];
        for (int i = 0; i < heroList.Count; i++)
        {
            equippedHeroes[i] = Resources.Load<HeroData>(heroList[i]);
        }
    }




    void LoadEquippedGuns()
    {
        string savedGunKeys = PlayerPrefs.GetString("EquippedGuns", "");
        string[] gunKeys = string.IsNullOrEmpty(savedGunKeys) ? defaultGunPaths : savedGunKeys.Split(',');

        equippedGuns = new GunData[gunKeys.Length];
        for (int i = 0; i < gunKeys.Length; i++)
        {
            equippedGuns[i] = Resources.Load<GunData>(gunKeys[i]);
        }
    }

    public int GetPlayerStrength()
    {
        int heroPower = 0;
        foreach (var hero in equippedHeroes)
        {
            if (hero != null)
                heroPower += Mathf.RoundToInt(hero.GetStrength());
        }

        int gunPower = 0;
        foreach (var gun in equippedGuns)
        {
            if (gun != null)
                gunPower += gun.damageBonus * gun.rarityMultiplier;
        }

        return heroPower + gunPower;
    }
}
