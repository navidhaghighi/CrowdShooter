using UnityEngine;
using UnityEngine.UI;

public class LevelBannerController : MonoBehaviour
{
    [Header("Assign your banners here")]
    public Image[] levelBanners; // Array of banner images

    [Header("Current level index")]
    public int currentLevelIndex = 0;

    [Header("Colors")]
    public Color highlightColor = Color.white;
    public Color greyedOutColor = new Color(0.5f, 0.5f, 0.5f, 1f);

    [Header("Current Level Banner")]
    public Image CurrentLevelBannerImage;   // The main banner image
    public Sprite[] levelSprites;           // Array of sprites for each level


    public void UpdateBannerDisplay()
    {
        currentLevelIndex = LevelManager.GetCurrentLevelIndex();
        if (levelBanners == null || levelBanners.Length == 0)
        {
            Debug.LogWarning("No banners assigned in the inspector!");
            return;
        }

        // Highlight current banner, grey out others
        for (int i = 0; i < levelBanners.Length; i++)
        {
            if (levelBanners[i] == null) continue;
            levelBanners[i].color = (i == currentLevelIndex) ? highlightColor : greyedOutColor;
        }

        // Update the main banner sprite
        if (CurrentLevelBannerImage != null && levelSprites != null && levelSprites.Length > 0)
        {
            if (currentLevelIndex >= 0 && currentLevelIndex < levelSprites.Length)
            {
                CurrentLevelBannerImage.sprite = levelSprites[currentLevelIndex];
            }
            else
            {
                Debug.LogWarning("Current level index is out of range for levelSprites array!");
            }
        }
    }
}
