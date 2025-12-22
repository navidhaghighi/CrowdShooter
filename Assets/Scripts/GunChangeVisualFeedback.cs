using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunChangeVisualFeedback : MonoBehaviour, IGunChangeReaction
{
    [System.Serializable]
    public class GunVisualEntry
    {
        public GunController.GunType gunType;
        public GameObject prefab;
    }

    [SerializeField] private Transform herdRoot;
    [SerializeField] private List<GunVisualEntry> gunVisuals = new();
    [SerializeField] private float heightAboveHerd = 2.5f;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float displayDuration = 2f;
    [SerializeField] private Vector3 initialRotationEuler = new Vector3(0f, 45f, 0f);

    private GameObject currentGunVisual;

    public void OnGunChange(GunController.GunType newGunType, float activeDuration)
    {
        if (herdRoot == null) return;

        GameObject prefab = GetPrefabForGun(newGunType);
        if (prefab == null) return;

        if (currentGunVisual != null)
            Destroy(currentGunVisual);

        Vector3 center = herdRoot.position;
        Vector3 spawnPos = center + Vector3.up * heightAboveHerd;
        Quaternion initialRotation = Quaternion.Euler(initialRotationEuler);

        currentGunVisual = Instantiate(prefab, spawnPos, initialRotation, transform);
        StartCoroutine(RotateAndDestroy(currentGunVisual));
    }

    private GameObject GetPrefabForGun(GunController.GunType type)
    {
        foreach (var entry in gunVisuals)
        {
            if (entry.gunType == type)
                return entry.prefab;
        }
        return null;
    }

    private IEnumerator RotateAndDestroy(GameObject gun)
    {
        float timer = 0f;
        while (timer < displayDuration)
        {
            gun.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
            timer += Time.deltaTime;
            yield return null;
        }

        Destroy(gun);
    }

    public void OnGunInitialized(GunController.GunType gunType)
    {
    }
}