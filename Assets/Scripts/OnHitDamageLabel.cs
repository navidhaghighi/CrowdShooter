using UnityEngine;

public class OnHitDamageLabel : MonoBehaviour,IHitReaction
{
    public Vector3 offset = new Vector3(0f, 1f, 0f);


    public void OnHit(int amount, GameObject hitObject)
    {
        Color dmgColor = Color.yellow; // vary by source if needed
        Vector3 spawnPos = hitObject.transform.position + offset;

        // ✅ Forward to centralized pool instead of instantiating
        DamageTextPool.Instance.Spawn(amount, spawnPos, dmgColor);
    }

}
