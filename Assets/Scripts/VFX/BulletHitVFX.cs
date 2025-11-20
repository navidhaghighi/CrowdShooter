using UnityEngine;

public class BulletHitVFX : MonoBehaviour,IGunShotReaction
{
    public void OnGunShot(Vector3 startPosition, float distance)
    {
        FXPoolManager.Instance.SpawnHitFX(startPosition + new Vector3(0f, 0f, distance));
    }

}
