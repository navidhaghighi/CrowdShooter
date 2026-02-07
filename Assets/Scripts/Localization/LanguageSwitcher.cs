using UnityEngine;
using UnityEngine.Localization.Settings;

public class LanguageSwitcher : MonoBehaviour
{

    public static LanguageSwitcher Instance;

    private void Awake()
    {

        Instance = this;
        InitializeLocalization();

    }
    public void SetLocale(string localeCode)
    {
        var locale = LocalizationSettings.AvailableLocales.GetLocale(localeCode);
        LocalizationSettings.SelectedLocale = locale;
    }

    public void InitializeLocalization()
    {
#if GOOGLEPLAY
        SetLocale("en-US");
#elif CAFEBAZAAR || MYKET
        SetLocale("fa-IR");
#endif


    }
}