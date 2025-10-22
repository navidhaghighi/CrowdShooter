using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Gate : MonoBehaviour, IDamageable
{
    private IGateEffect effectHandler;
    private GateEffectInfo gateInfo;
    [HideInInspector]
    public UnityEvent<GateEffectInfo, int> onGateActivated = new UnityEvent<GateEffectInfo, int>();
    public TextMeshProUGUI hitCounterText;
    public RawImage iconImage;
    public List<Image> coloredImages;
    [SerializeField] private float triggerDistance = 0.5f;

    private CombatUnitManager unitManager => CombatUnitManager.Instance;

    public void Initialize(GateEffectInfo info, GunDatabase gunDatabase)
    {
        gateInfo = info;
        effectHandler = GateEffectFactory.CreateHandler(info);
        effectHandler.Initialize(this, info);
    }

    void Update()
    {
        foreach (var soldier in unitManager.GetAllUnits().ToList())
        {
            if (soldier == null) continue;
            if (IsTouchingGate(soldier.transform.position))
            {
                effectHandler.OnSoldierTouch(soldier);
            }
        }
    }

    public void TakeDamage(int amount)
    {
        effectHandler.OnDamage(amount);
    }

    public void SetCounterText(string text)
    {
        if (hitCounterText != null)
            hitCounterText.text = text;
    }

    public void SetColor(Color color)
    {
        foreach (var img in coloredImages)
            img.color = color;
    }

    bool IsTouchingGate(Vector3 soldierPos)
    {
        return Vector3.Distance(soldierPos, transform.position) <= triggerDistance;
    }
}
