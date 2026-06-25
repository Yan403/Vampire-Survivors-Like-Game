using UnityEngine;

public class ProjectileWeapon : Weapon
{
    protected float CurrentAttackInterval;
    protected int CurrentAttackCount; //Number of times this attack will happen

    protected override void Update()
    {
        base.Update();

        //Otherwise, if the attack interval goes from above 0 to below, we also call attack
        if(CurrentAttackInterval > 0)
        {
            CurrentAttackInterval -= Time.deltaTime;

            if(CurrentAttackInterval <= 0)
            {
                Attack(CurrentAttackCount);
            }
        }
    }
    public override bool CanAttack()
    {
        if(CurrentAttackCount > 0)
        {
            return true;
        }
        return base.CanAttack();
    }
    protected override bool Attack(int AttackCount = 1)
    {
        //If no projectile prefab is assigned, leave a warning message
        if(!CurrentStats.ProjectilePrefab)
        {
            Debug.LogWarning(string.Format("Projectile prefab has not been set for {0}", name));
            ActivateCooldown();
            return false;
        }

        //Can we attack?
        if(!CanAttack())
        {
            return false;
        }

        //Otherwise, calculate the angle and offset of our spawned projectile
        float SpawnAngle = GetSpawnAngle();

        //If there is a proc effect, play it on the player
        if(CurrentStats.ProcEffect)
        {
            Destroy(Instantiate(CurrentStats.ProcEffect, Owner.transform), 5f);
        }

        //And spawn a copy of the projectile
        Projectile Prefab = Instantiate(CurrentStats.ProjectilePrefab,
            Owner.transform.position + (Vector3)GetSpawnOffset(SpawnAngle),
            Quaternion.Euler(0, 0, SpawnAngle)
            );

        Prefab.weapon = this;
        Prefab.Owner = Owner;

        ActivateCooldown(true);

        AttackCount--;

        //Do we perform another attack?
        if(AttackCount > 0)
        {
            CurrentAttackCount = AttackCount;
            CurrentAttackInterval = ((WeaponData)Data).BaseStats.ProjectileInterval;
        }

        return true;
    }

    //Gets which direction the projectile should face when spawning
    protected virtual float GetSpawnAngle()
    {
        return Mathf.Atan2(Movement.LastMovedVector.y, Movement.LastMovedVector.x) * Mathf.Rad2Deg;
    }

    //Generates a random point to spawn the projectile on, and
    //rotates the facing of the point by SpawnAngle

    protected virtual Vector2 GetSpawnOffset(float spawnAngle = 0)
    {
        return Quaternion.Euler(0, 0, spawnAngle) * new Vector2(
            Random.Range(CurrentStats.SpawnVariance.xMin, CurrentStats.SpawnVariance.xMax),
            Random.Range(CurrentStats.SpawnVariance.yMin, CurrentStats.SpawnVariance.yMax)
            );
    }
}
