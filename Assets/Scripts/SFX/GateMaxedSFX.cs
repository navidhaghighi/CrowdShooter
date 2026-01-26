using UnityEngine;

public class GateMaxedSFX : MonoBehaviour,IGateMaxReachedReaction
{
    public string sfxName = "gate_max_sfx";
    public void OnGateMaxReached(int maxValue)
    {
        SoundManager.Instance.PlaySound(sfxName,transform.position);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


}
