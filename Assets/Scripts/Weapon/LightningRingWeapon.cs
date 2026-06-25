using UnityEngine;
using System.Collections.Generic;

public class LightningRingWeapon : ProjectileWeapon
{
    List<EnemyStats> AllSelectedEnemies = new();

    protected override bool Attack(int AttackCount = 1)
    {
        //If no projectile prefab is assigned, leave a warning message
        if (!CurrentStats.HitEffect)
        {
            Debug.LogWarning(string.Format("Hit effect prefab has not been set for {0}", name));
            ActivateCooldown();
            return false;
        }

        //If there is no projectile assigned, set the weapon on cooldown
        if (!CanAttack())
        {
            return false;
        }

        //If the cooldown is less than 0, this is the first firing of the weapon.
        //Refresh the array of selected enemies
        if(CurrentCooldown <= 0)
        {
            AllSelectedEnemies = new(FindObjectsByType<EnemyStats>(0));
            ActivateCooldown();
            CurrentAttackCount = AttackCount;
        }

        //Find an enemy in the map to strike with lightning
        EnemyStats Target = PickEnemy();

        if(Target)
        {
            DamageArea(Target.transform.position, GetArea(), GetDamage());
            Instantiate(CurrentStats.HitEffect, Target.transform.position, Quaternion.identity);
        }

        //If there is a proc effect, play it on the player
        if (CurrentStats.ProcEffect)
        {
            Destroy(Instantiate(CurrentStats.ProcEffect, Owner.transform), 5f);
        }

        //If we have more than 1 attack count
        if (AttackCount > 0)
        {
            CurrentAttackCount = AttackCount - 1;
            CurrentAttackInterval = CurrentStats.ProjectileInterval;
        }
            
        return true;
    }

    //Randomly picks an enemy on screen
    EnemyStats PickEnemy()
    {
        EnemyStats Target = null;
        while(!Target && AllSelectedEnemies.Count > 0)
        {
            int idx = Random.Range(0, AllSelectedEnemies.Count);
            Target = AllSelectedEnemies[idx];

            //If the target is already dead, remove it and skip it
            if(!Target)
            {
                AllSelectedEnemies.RemoveAt(idx);
                continue;
            }

            //Check if enemy is on screen
            //If the enemy is missing a renderer, it cannot be struck, as we cannot
            //check whether it is on the screen or not.
            Renderer r = Target.GetComponent<Renderer>();
            if(!r || !r.isVisible)
            {
                AllSelectedEnemies.Remove(Target);
                Target = null;
                continue;
            }
        }

        AllSelectedEnemies.Remove(Target);
        return Target;
    }

    //Deals damage in an area
    void DamageArea(Vector2 Position, float Radius, float Damage)
    {
        Collider2D[] Targets = Physics2D.OverlapCircleAll(Position, Radius);
        foreach(Collider2D t in Targets)
        {
            EnemyStats ES = t.GetComponent<EnemyStats>();
            if(ES)
            {
                ES.TakeDamage(Damage, transform.position);
                ApplyBuffs(ES);
            }
        }
    }
}
