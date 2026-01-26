using UnityEngine;
using DG.Tweening;

public class RecoilReaction : MonoBehaviour, IGunShotTarget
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

    public void OnGunShotTarget(ITargetable target, int damage, Vector3 startPosition, Vector3 direction, float distance)
    {
        // Kick back then return
        weaponTransform.DOLocalMove(originalLocalPos + Vector3.back * recoilDistance, recoilDuration)
            .OnComplete(() =>
                weaponTransform.DOLocalMove(originalLocalPos, recoilDuration)
            );
    }

}