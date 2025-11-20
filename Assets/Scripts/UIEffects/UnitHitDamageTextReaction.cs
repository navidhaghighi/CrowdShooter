using UnityEngine;

public class UnitHitDamageTextReaction : MonoBehaviour, IHitReaction
{
    [SerializeField] private GameObject damageTextPrefab; // prefab with DamageText script
    public Vector3 offset = new Vector3(0f,5f,0f);

    public void OnHit(int amount , GameObject hitObject)
    {

        // Example: use gate.damage or a fixed value
        Color dmgColor = Color.yellow;    // could vary by source (bomb, melee, etc.)

        // Instantiate prefab and directly use cached type
        var dmgObj = Instantiate(damageTextPrefab, hitObject.transform.position + offset, Quaternion.identity);
        var dmgText = dmgObj.GetComponent<DamageText>(); // safe, but type known
        dmgText.Initialize(amount, dmgColor);
    }
}
