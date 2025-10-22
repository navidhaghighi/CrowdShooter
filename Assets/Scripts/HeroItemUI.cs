using UnityEngine;
using UnityEngine.UI;

public class HeroItemUI : MonoBehaviour
{
    public Image image;
    public GameObject plusIcon;
    private bool isInitialized = false;
    public void Initialize(string heroIconpath)
    {
        image.gameObject.SetActive(true);
        plusIcon.gameObject.SetActive(false);
        Texture2D heroIcon = Resources.Load<Texture2D>(heroIconpath);
        image.sprite = Sprite.Create(heroIcon, new Rect(0, 0, heroIcon.width, heroIcon.height), new Vector2(0.5f, 0.5f));
        isInitialized = true;
    }

    public bool IsInitialized()
    {
        return isInitialized;
    }
}
