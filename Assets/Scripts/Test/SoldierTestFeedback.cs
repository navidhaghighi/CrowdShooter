using UnityEngine;

public class SoldierExplosionTest : MonoBehaviour
{
    [SerializeField] private GameObject skullImage;
    [SerializeField] private UnitFlashOnHit flashComponent;

    public void ReactToExplosion(ExplosionFeedbackData data)
    {
        // Show skull
        if (skullImage != null)
        {
            skullImage.SetActive(true);
            StartCoroutine(HideSkullAfterDelay());
        }

        // Flash soldier
        if (flashComponent != null)
            flashComponent.Flash();
    }

    private System.Collections.IEnumerator HideSkullAfterDelay()
    {
        yield return new WaitForSeconds(2f);
        skullImage.SetActive(false);
    }
}
