using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "GateEffects/Composite")]
public class CompositeGateInfo : GateEffectInfo
{
    public List<GateEffectInfo> infos = new List<GateEffectInfo>();
}
