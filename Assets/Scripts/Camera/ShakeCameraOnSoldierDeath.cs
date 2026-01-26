using UnityEngine;

public class ShakeCameraOnSoldierDeath : MonoBehaviour,ISoldierCountChangedReaction
{
    public void OnSoldierCountChanged(int newCount, int delta, bool silent)
    {
        if (delta < 0 && !silent)
        {
            CameraShake.Instance.Shake();
        }
    }


}
