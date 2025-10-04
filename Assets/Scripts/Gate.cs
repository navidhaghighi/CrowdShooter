using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Gate : MonoBehaviour
{
    private int currentHits = 0;
    private GateSpawnInfo spawnInfo;

    public UnityEvent<GateSpawnInfo, int> onGateActivated = new UnityEvent<GateSpawnInfo, int>();
    public TextMeshProUGUI hitCounterText;
    public UnityEvent<int> onGateHit;
    public RawImage iconImage;
    public void Initialize(GateSpawnInfo info,GunDatabase gunDatabase)
    {
        spawnInfo = info;
        

        if(info.effectType == GateEffectType.ChangeGun && gunDatabase != null)
        {
            hitCounterText.text = info.requiredHits.ToString();

            var gunData = gunDatabase.GetGun(info.newGunType);
            if (gunData != null && string.IsNullOrEmpty( gunData.iconPath )==false&& iconImage != null)
            {
                iconImage.texture =Resources.Load<Texture>(  gunData.iconPath);
            }
        }
        else 
        {
            currentHits = info.effectValue;
            hitCounterText.text = info.effectValue.ToString();
            if (iconImage != null)
                iconImage.gameObject.SetActive(false);
        }
    }

    void Start()
    {
        var trigger = GetComponent<GateTrigger>();
        if (trigger != null)
        {
            trigger.onGateEntered.AddListener(OnGateEntered);
        }
    }

    public void OnGateEntered(Collider other)
    {
        if (spawnInfo == null) return;

        if (other.CompareTag("Bullet"))
        {
            currentHits++;
            hitCounterText.text = currentHits.ToString();
            if (spawnInfo.effectType == GateEffectType.ChangeGun)
            {
                if (spawnInfo.requiredHits > 0 && currentHits >= spawnInfo.requiredHits)
                {
                    onGateActivated.Invoke(spawnInfo, currentHits);
                    gameObject.SetActive(false);
                }
            }
            other.gameObject.SetActive(false); // Deactivate bullet


        }
        else if (other.CompareTag("Player") && spawnInfo.effectType == GateEffectType.MultiplySoldiers)
        {
            onGateActivated.Invoke(spawnInfo, currentHits);
            gameObject.SetActive(false);
        }
    }
}
