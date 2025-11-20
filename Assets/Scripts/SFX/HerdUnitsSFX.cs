using UnityEngine;

public class HerdUnitsSFX : MonoBehaviour, IHerdReaction
{
    public void OnHerdCountChanged(int newCount, bool gained)
    {
        if(gained)
        {
            // Play sound effect for gaining a herd unit
            SoundManager.Instance.PlaySound("unit_spawn",transform.position);
        }
        else
        {
            // Play sound effect for losing a herd unit
            SoundManager.Instance.PlaySound("negative_beep", transform.position);
        }
    }
}
