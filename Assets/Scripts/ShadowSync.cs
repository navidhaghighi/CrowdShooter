using UnityEngine;

public class ShadowSync : MonoBehaviour
{
    public SpriteRenderer source;
    private SpriteRenderer shadow;

    void Awake()
    {
        shadow = GetComponent<SpriteRenderer>();
    }

    void LateUpdate()
    {
        shadow.sprite = source.sprite;
    }
}
