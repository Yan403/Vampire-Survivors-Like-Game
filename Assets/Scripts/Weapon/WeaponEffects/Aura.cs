using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// An aura is a damage-over-time effect that applies to a specific area in timed intervals.
/// Is is used to give the funcionality of Garlic, and it can also be used to spawn holy
/// water effects as well.
/// </summary>

public class Aura : WeaponEffect
{
    Dictionary<EnemyStats, float> AffectedTargets = new();
    List<EnemyStats> TargetsToUnaffect = new();

    // Update is called once per frame
    void Update()
    {
        Dictionary<EnemyStats, float> AffectedTargetsCopy = new(AffectedTargets);

        //Loop through every target affected by the aura, and reduce the cooldown
        //of the aura for it. If the cooldown reaches 0, deal damage to it.
        foreach(KeyValuePair<EnemyStats, float> pair in AffectedTargetsCopy)
        {
            AffectedTargets[pair.Key] -= Time.deltaTime;
            if(pair.Value <= 0)
            {
                if(TargetsToUnaffect.Contains(pair.Key))
                {
                    //If the target is marked for removal, remove it.
                    AffectedTargets.Remove(pair.Key);
                    TargetsToUnaffect.Remove(pair.Key);
                }
                else
                {
                    //Reset the cooldown and deal damage.
                    Weapon.Stats stats = weapon.GetStats();
                    AffectedTargets[pair.Key] = stats.Cooldown * Owner.Stats.Cooldown;
                    pair.Key.TakeDamage(GetDamage(), transform.position, stats.Knockback);

                    weapon.ApplyBuffs(pair.Key); //Apply all assigned buff to the target

                    //Play the hit effect if it is assigned
                    if(stats.HitEffect)
                    {
                        Destroy(Instantiate(stats.HitEffect, pair.Key.transform.position, Quaternion.identity), 5f);
                    }
                }
            }
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.TryGetComponent(out EnemyStats ES))
        {
            //If the target is not yet affected by this aura, add it
            //to our list of affected targets.
            if(!AffectedTargets.ContainsKey(ES))
            {
                //Always starts with an interval of 0, so that it will get
                //damaged in the next Update() tick
                AffectedTargets.Add(ES, 0);
            }
            else
            {
                if(TargetsToUnaffect.Contains(ES))
                {
                    TargetsToUnaffect.Remove(ES);
                }
            }
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.TryGetComponent(out EnemyStats ES))
        {
            //Do not directly remove the target upon leaving,
            //because we still have to track their cooldowns.
            if(AffectedTargets.ContainsKey(ES))
            {
                TargetsToUnaffect.Add(ES);
            }
        }
    }
}
