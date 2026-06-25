using UnityEngine;

/// <summary>
/// Component to be attached to all Weapon prefabs. The weapon prefab works together with the WeaponData
/// ScriptableObjects to manage and run the behaviours of all weapons in the game.
/// </summary>
public abstract class Weapon : Item
{
    [System.Serializable]

    public class Stats : LevelData
    {

        [Header("Visuals")]
        public Projectile ProjectilePrefab; //If attached, a projectile will spawn every time the weapon is equipped
        public Aura AuraPrefab; //If attached, an aura will spawn when weapon is equipped
        public ParticleSystem HitEffect, ProcEffect;
        public Rect SpawnVariance;

        [Header("Values")]
        public float Lifespan; //If 0, it will last forever
        public float Damage, DamageVariance, Area, Speed, Cooldown, ProjectileInterval, Knockback;
        public int Number, Piercing, MaxInstances;

        public EntityStats.BuffInfo[] appliedBuffs;

        //Allow us to use the + operator to add 2 stats together
        //Very important later when we want to increase our weapon stats
        public static Stats operator +(Stats s1, Stats s2)
        {
            Stats Result = new Stats();
            Result.Name = s2.Name ?? s1.Name;
            Result.Description = s2.Description ?? s1.Description;
            Result.ProjectilePrefab = s2.ProjectilePrefab ?? s1.ProjectilePrefab;
            Result.AuraPrefab = s2.AuraPrefab ?? s1.AuraPrefab;
            Result.HitEffect = s2.HitEffect == null ? s1.HitEffect : s2.HitEffect;
            Result.ProcEffect = s2.ProcEffect == null ? s1.ProcEffect : s2.ProcEffect;
            Result.SpawnVariance = s2.SpawnVariance;
            Result.Lifespan = s1.Lifespan + s2.Lifespan;
            Result.Damage = s1.Damage + s2.Damage;
            Result.DamageVariance = s1.DamageVariance + s2.DamageVariance;
            Result.Area = s1.Area + s2.Area;
            Result.Speed = s1.Speed + s2.Speed;
            Result.Cooldown = s1.Cooldown + s2.Cooldown;
            Result.Number = s1.Number + s2.Number;
            Result.Piercing = s1.Piercing + s2.Piercing;
            Result.ProjectileInterval = s1.ProjectileInterval + s2.ProjectileInterval;
            Result.Knockback = s1.Knockback + s2.Knockback;
            Result.appliedBuffs = s2.appliedBuffs == null || s2.appliedBuffs.Length <= 0 ? s1.appliedBuffs : s2.appliedBuffs;

            return Result;
        }

        //Get damage dealt
        public float GetDamage()
        {
            return Damage + Random.Range(0, DamageVariance);
        }
    }

    protected Stats CurrentStats;

    protected float CurrentCooldown;

    protected PlayerMovement Movement; //Reference to the player's movement

    //For dynamically created weapons, call initialize to set everything up
    public virtual void Initialize(WeaponData data)
    {
        base.Initialize(data);
        this.Data = data;
        CurrentStats = data.BaseStats;
        Movement = GetComponentInParent<PlayerMovement>();
        ActivateCooldown();
    }
    protected virtual void Update()
    {
        CurrentCooldown -= Time.deltaTime;
        if(CurrentCooldown <= 0f) //Once the cooldown becomes 0, attack
        {
            Attack(CurrentStats.Number + owner.Stats.Amount);
        }
    }

    //Levels up the weapon by 1, and calculates the corresponding stats.
    public override bool DoLevelUp(bool updateUI = true)
    {
        base.DoLevelUp(updateUI);
        //Prevent level up if we are already at max level.
        if(!CanLevelUp())
        {
            Debug.LogWarning(string.Format("Cannot level up {0} to Level {1}, max level of {2} already reached.", name, CurrentLevel, Data.MaxLevel));
            return false;
        }

        //Otherwise, add stats of the next level to our weapon
        CurrentStats += (Stats)Data.GetLevelData(++CurrentLevel);
        return true;
    }

    //Lets us check whether this weapon can attack at this current moment
    public virtual bool CanAttack()
    {
        if(Mathf.Approximately(owner.Stats.Might, 0))
        {
            return false;
        }

        return CurrentCooldown <= 0;
    }

    //Performs an attack with the weapon
    //Returns true if the attack was successful
    //Ths doesn't do anything. We have to override this at the child class to add a behaviour
    protected virtual bool Attack(int AttackCount = 1)
    {
        if(CanAttack())
        {
            ActivateCooldown();
            return true;
        }
        
        return false;
    }

    //Gets the amount of damage that the weapon is supposed to deal
    //Factoring in the weapon's stats (including damage variance),
    //as well as the character's Might stat
    public virtual float GetDamage()
    {
        return CurrentStats.GetDamage() * owner.Stats.Might;
    }
    public virtual float GetArea()
    {
        return CurrentStats.Area * owner.Stats.Area;
    }

    //For retrieving the weapon's stats

    public virtual Stats GetStats() { return CurrentStats; }

    //Refreshes the cooldown of the weapon
    //If <strict> is true, refreshes only when CurrentCooldown < 0
    public virtual bool ActivateCooldown(bool strict = false)
    {
        //When <strict> is enabled and the cooldown is not yet finished,
        //do not refresh the cooldown.
        if(strict && CurrentCooldown > 0)
        {
            return false;
        }

        //Calculate what the cooldown is going to be, factoring in the cooldown
        //reduction stat in the player character
        float ActualCooldown = CurrentStats.Cooldown * Owner.Stats.Cooldown;

        //Limit the maximum cooldown to the actual cooldown, so we cannot increase
        //the cooldown above the cooldown stat if we accidentally call this function
        //multiple times
        CurrentCooldown = Mathf.Min(ActualCooldown, CurrentCooldown + ActualCooldown);

        return true;
    }

    //Makes the weapon apply its buff to a targeted EntityStats object.
    public void ApplyBuffs(EntityStats e)
    {
        //Apply all assigned buffs to the target
        foreach(EntityStats.BuffInfo b in GetStats().appliedBuffs)
        {
            e.ApplyBuff(b, owner.Actual.Duration);
        }
    }
}
