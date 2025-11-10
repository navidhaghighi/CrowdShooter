using UnityEngine;

// Flash red on a single SpriteRenderer using MaterialPropertyBlock
public class HitFlashSpriteRenderer : MonoBehaviour
{
    private SpriteRenderer sr;
    private MaterialPropertyBlock block;
    private float flashTimer = 0f;
    private const float flashDuration = 0.2f;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();
    }

    public void TriggerFlash()
    {
        flashTimer = flashDuration;
    }

    void Update()
    {
        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            float strength = flashTimer / flashDuration;

            sr.GetPropertyBlock(block);
            block.SetFloat("_FlashStrength", strength);
            block.SetColor("_FlashColor", Color.red);
            sr.SetPropertyBlock(block);
        }
    }
}
