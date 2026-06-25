using NUnit.Framework.Constraints;
using UnityEngine;

public class WhipWeapon : ProjectileWeapon
{
    int CurrentSpawnCount; //How many times the whip has been attacking in this iteration
    float CurrentSpawnYOffset; //If there are more than 2 whips, we will start offsetting it upwards

    protected override bool Attack(int AttackCount = 1)
    {
        //If no projectile prefab is assigned, leave a warning message
        if(!CurrentStats.ProjectilePrefab)
        {
            Debug.LogWarning(string.Format("Projectile prefab has not been set for {0}", name));
            ActivateCooldown();
            return false;
        }

        //If there is no projectile assigned, set the weapon on cooldown
        if(!CanAttack())
        {
            return false;
        }

        //Is this is the first time the attack has been fired,
        //we reset the CurrentSpawnCount
        if(CurrentCooldown <= 0)
        {
            CurrentSpawnCount = 0;
            CurrentSpawnYOffset = 0f;
        }

        //Otherwise, calculate the angle and offset of our spawned projectile.
        //Then, if <CurrentSpawnCount> is even (i.e more than 1 projectile),
        //we flip the direction of the spawn
        float SpawnDir = Mathf.Sign(Movement.LastMovedVector.x) * (CurrentSpawnCount % 2 != 0 ? -1 : 1);
        Vector2 SpawnOffset = new Vector2(SpawnDir * Random.Range(CurrentStats.SpawnVariance.xMin, CurrentStats.SpawnVariance.xMax), CurrentSpawnYOffset);

        //If there is a proc effect, play it on the player
        if (CurrentStats.ProcEffect)
        {
            Destroy(Instantiate(CurrentStats.ProcEffect, Owner.transform), 5f);
        }

        //And spawn a copy of the projectile
        Projectile Prefab = Instantiate(CurrentStats.ProjectilePrefab, Owner.transform.position + (Vector3)SpawnOffset, Quaternion.identity);
        Prefab.Owner = Owner; //Set ourselves to be the owner

        //Flip the projectile's sprite
        if(SpawnDir < 0)
        {
            Prefab.transform.localScale = new Vector3(-Mathf.Abs(Prefab.transform.localScale.x),
                Prefab.transform.localScale.y, Prefab.transform.localScale.z);
        }

        //Assign the stats
        Prefab.weapon = this;
        ActivateCooldown();
        AttackCount--;

        //Determine where the next projectile should spawn
        CurrentSpawnCount++;
        if(CurrentSpawnCount > 1 && CurrentSpawnCount % 2 == 0)
        {
            CurrentSpawnYOffset += 1;
        }

        //Do we perform another attack?
        if(AttackCount > 0)
        {
            CurrentAttackCount = AttackCount;
            CurrentAttackInterval = ((WeaponData)Data).BaseStats.ProjectileInterval;
        }

        return true;
    }
}
