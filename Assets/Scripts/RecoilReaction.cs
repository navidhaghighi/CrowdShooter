using UnityEngine;
using DG.Tweening;

public class RecoilReaction : MonoBehaviour, IGunShotReaction
{
    [SerializeField] private Transform weaponTransform;
    [SerializeField] private float recoilDistance = 0.1f;
    [SerializeField] private float recoilDuration = 0.05f;

    private Vector3 originalLocalPos;

    void Awake()
    {
        if (weaponTransform == null) weaponTransform = transform;
        originalLocalPos = weaponTransform.localPosition;
    }

    public void OnGunShot(GunController.GunType gunType, Vector3 start, Vector3 direction, float distance)
    {
        // Kick back then return
        weaponTransform.DOLocalMove(originalLocalPos + Vector3.back * recoilDistance, recoilDuration)
            .OnComplete(() =>
                weaponTransform.DOLocalMove(originalLocalPos, recoilDuration)
            );
    }
}