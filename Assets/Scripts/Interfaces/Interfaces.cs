using UnityEngine;

public interface IHitReaction
{
    void OnHit(int amount,GameObject hitObject);
}

public interface IDeathReaction
{
    void OnDeath();
}

public interface IBombReaction
{
    void OnExplode(GameObject bomb);
    void OnCountdownStart(float fuseTime, float explosionRadius);
    void OnCountdownUpdate(float progress);
}


public interface IUnitSpawnReaction
{
    void OnUnitSpawn(CombatUnit spawnedUnit);
}

public interface IGunShotReaction
{
    void OnGunShot(GunController.GunType gunType,Vector3 gunShotPoint);
}

public interface IGunChangeReaction
{
    void OnGunChange(GunController.GunType newGunType);
}

public interface IGateHitReaction
{
    void OnGateHit(Gate gate);
}

public interface IGateHitUnitReaction
{
    void OnGateHitUnit(CombatUnit unit,int currentHits);
}   

public interface IGateExplosionReaction
{
    void OnGateExplode(Vector3 position, float radius);
}

public interface IGateValueReaction
{
    void OnGateValueChanged(int value);
}



