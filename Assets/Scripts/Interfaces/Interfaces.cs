using System;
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
//most enemies are suicide bombers, so they come at soldiers and explode themselves.
public interface ISelfExplodeReaction
{
    // Called when self exploder begins its run toward a target
    void OnSelfExplodeStart(GameObject bomber, Transform target);

    // Called if bomber gets close enough and explodes
    void OnExplode(GameObject bomber);

    // Called if bomber explodes due to timer expiring (failsafe)
    void OnTimedOut(GameObject bomber);
}

public interface IHerdReaction
{
    void OnHerdCountChanged(int newCount, bool gained);
}

public interface IOnGateChangedSoldiers
{
    void OnGateChangedSoldiers(int changeAmount);
}



public interface IUnitSpawnReaction
{
    void OnUnitSpawn(CombatUnit spawnedUnit);
}

public interface IGunShotReaction
{
    void OnGunShot(Vector3 startPosition,float distance);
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

public interface IGateStageChangedReaction
{
    void OnGateStageChanged(int newStage);
}

public interface IGateValueReaction
{
    void OnGateValueChanged(int value);
}

public interface IGunArrivalNotifier
{
    void RegisterOnArrival(Action callback);
}

