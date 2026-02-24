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

public interface IAttackInitiatedReaction
{
    void OnAttack();
}

public interface IAttackHappenedReaction
{
    void OnAttackHappened();
}



public interface IBossEvents
{

    void Died();
    void StartedWalking();
    void StoppedWalking();

}
public interface IHealthValueChangedReaction
{
    void OnHealthValueChanged(int newHealth);
}


public interface ISoldierCountChangedReaction
{
    void OnSoldierCountChanged(int newCount, int delta,bool silent);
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


public interface IGameplaySequence
{
    bool IsFinished { get; }
    bool IsSuccessful { get; }
    void Run();
    void Reset();
}
public interface IFailureCondition
{
    bool CheckFailure();
}

public interface IIdentifiableStep
{
    string StepID { get; }
}


public interface IGameplayStep
{
    bool IsFinished { get; set; }
    bool IsSuccessful { get; set; }
    void Run();
    void Reset();
}



public interface ISoldierEvents
{
    void OnSoldierStateChanged(Soldier soldier, SoldierState newState);
    void OnSoldierInitialized(Soldier soldier);
}

public interface IStatusEffectReaction
{
    void OnEffectApplied(GunEffectType effect, GameObject enemy);
    void OnEffectRemoved(GunEffectType effect, GameObject enemy);
}

public interface IEnemyEffectReaction
{
    void OnEffectActivated(InlineGateEffect effect);
    void OnEffectExpired(InlineGateEffect effect);
}

public interface IGunShotTarget
{
    void OnGunShotTarget(ITargetable target, int damage, Vector3 startPosition, Vector3 direction, float distance);
}

public interface IShootingReaction
{
    void OnStartShooting();
    void OnStopShooting();
}

public interface IBankedSoldiersChangedReaction
{
    void OnBankedSoldiersChanged(int newCount);   // called on upgrade
    void OnSoldiersInitialized(int initialCount); // called once at startup
}

public interface IAttackUpgradeReaction
{
    void OnAttackUpgrade(int oldValue, int newValue, int newLevel);   // called on upgrade
    void OnAttackInitialized(int level);                             // called once at startup
}



public interface IDefenseUpgradeReaction
{
    void OnDefenseUpgrade(int oldValue, int newValue, int newLevel);  // called on upgrade
    void OnDefenseInitialized(int level);                            // called once at startup
}


public interface IGunChangeReaction
{
    void OnGunInitialized(GunController.GunType gunType);
    void OnGunChange(GunController.GunType newGunType, float activeDuration);
}

public interface IGateBehavior
{
    void OnInitialize(Gate gate, InlineGateEffect info);
    void OnHit(Gate gate, int amount, Vector3 hitPoint, Vector3 hitNormal);
    void OnDisabled(Gate gate);
}

public interface IWidthSource
{
    float GetWidth();
}



public interface IGateHitReaction
{
    void OnGateHit(Gate gate, Vector3 hitPoint, Vector3 hitNormal);
}

public interface IExplosionFeedbackReaction
{
    void OnExplosionFeedback(ExplosionFeedbackData data);
}


public interface IEnemyEvents
{
    public void OnEnemyKilled(EnemyController enemy);

}
public interface IGateMaxReachedReaction
{
    void OnGateMaxReached(int maxValue);
}

public interface IGateHitCounterInitialized
{
    void HitCounterInitialized(int currentHit, int maximumHits);
}

public interface ICoinsEarnedReaction
{
    void OnCoinsEarned(int amount);
}

public interface ICoinTotalChangedReaction
{
    void OnCoinTotalChanged(int newTotal);
}

public interface IIncomeUpgradeReaction
{
    void OnIncomeUpgrade(int currentLevel);
    void OnIncomeInitialized(int level);
}

public interface ILevelEvents
{
    void OnStartSequenceEnded();
    void OnStartSequenceBegan();
    void OnLevelStarted(LevelData level);
    void OnLevelWon(LevelData level);
    void OnLevelFailed(LevelData level);
}


// Define a common interface for video ads
public interface IVideoAdProvider
{
    void Initialize();
    void LoadAd();
    bool IsAdReady();
    void ShowAd(Action onReward, Action onClosed);

    // Interstitial support
    void LoadInterstitial();
    bool IsInterstitialReady();
    void ShowInterstitialAd(Action onClosed);
}


public interface IGateLifeCycle
{
    void OnGateEnabled(Gate gate);
    void OnGateDisabled(Gate gate);
}

public interface IGateHitUnitReaction
{
    void OnGateHitUnit(CombatUnit unit);
}   

public interface IGateExplosionReaction
{
    void OnGateExplode(Vector3 position, float radius);
}

public interface IGateStageChangedReaction
{
    void OnGateStageChanged(int newStage);
}

public interface IGate : ITargetable
{
    void Initialize(InlineGateEffect info, GunDatabase gunDatabase, GateMover mover);
}


public interface IGateValueReaction
{
    void OnGateValueChanged(int value);
}

public interface IGunArrivalNotifier
{
    void RegisterOnArrival(Action callback);
}

public interface IHerdEffect
{
    string EffectName { get; }
    Color EffectColor { get; }

    float Threshold { get; }          // damage required to activate
    float AccumulatedDamage { get; }  // how much damage so far
    bool Activated { get; }           // has threshold been reached?

    float Duration { get; }           // active duration
    float Remaining { get; }          // remaining active time

    void OnDamage(float amount);
    void Update(float deltaTime);
    bool IsExpired { get; }
    float GetSpeedMultiplier();
}
public interface IHerdEffectReaction
{
    void OnEffectActivated(IHerdEffect effect, EnemyHerdController herd);
    void OnEffectExpired(IHerdEffect effect, EnemyHerdController herd);
}
