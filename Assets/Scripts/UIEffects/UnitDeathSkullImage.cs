using UnityEngine;

public class UnitDeathSkullImage : MonoBehaviour,IDeathReaction
{
    [SerializeField]
    private SpriteRenderer skullImage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        skullImage.gameObject.SetActive(false);

    }
    public void OnDeath()
    {
        skullImage.gameObject.SetActive(true);
    }




}
