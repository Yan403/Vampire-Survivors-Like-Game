using UnityEngine;

/// <summary>
/// Component that ou attach to all projectile prefabs. All spawned projectiles will fly in the direction
/// they are facing and deal damage when they hit an object.
/// </summary>

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : WeaponEffect
{
    public enum DamageSource { projectile, owner};
    public DamageSource damageSource = DamageSource.projectile;
    public bool HasAutoAim = false;
    public Vector3 RotationSpeed = new Vector3(0, 0, 0);

    protected Rigidbody2D rb;
    protected int piercing;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Weapon.Stats stats = weapon.GetStats();

        if(rb.bodyType == RigidbodyType2D.Dynamic)
        {
            rb.angularVelocity = RotationSpeed.z;
            rb.linearVelocity = weapon.Owner.Stats.Speed * stats.Speed * transform.right;
        }

        //Prevent the area from being 0, as it hides the projectile.
        float area = weapon.GetArea();
        if(area <= 0)
        {
            area = 1;
        }

        transform.localScale = new Vector3(area * Mathf.Sign(transform.localScale.x), area * Mathf.Sign(transform.localScale.y), 1);

        //Set how much piercing this object has
        piercing = stats.Piercing;

        //Destroy the projectile after its lifespan expires
        if(stats.Lifespan > 0)
        {
            Destroy(gameObject, stats.Lifespan);
        }

        //If the projectile is auto-aiming, automatically find a suitable enemy
        if(HasAutoAim)
        {
            AcquireAutoAimFacing();
        }
    }

    //If the projectile is homing, it will automatically find a suitable target
    //to move towards

    public virtual void AcquireAutoAimFacing()
    {
        float AimAngle; //We need to determine where to aim

        //Find all enemies on the screen
        EnemyStats[] Targets = FindObjectsByType<EnemyStats>(FindObjectsSortMode.None);

        //Select a random enemy (if there is at least 1)
        //Otherwise, pick a random angle

        if(Targets.Length > 0)
        {
            EnemyStats SelectedTarget = Targets[Random.Range(0, Targets.Length)];
            Vector2 Difference = SelectedTarget.transform.position - transform.position;
            AimAngle = Mathf.Atan2(Difference.y, Difference.x) * Mathf.Rad2Deg;
        }
        else
        {
            AimAngle = Random.Range(0f, 360f);
        }

        //Point the projectile towards where we are aiming at
        transform.rotation = Quaternion.Euler(0, 0, AimAngle);
    }
    protected virtual void FixedUpdate()
    {
        //Only drive movement ourselves if this is a kinematic
        if(rb.bodyType == RigidbodyType2D.Kinematic)
        {
            Weapon.Stats stats = weapon.GetStats();
            transform.position += transform.right * stats.Speed * weapon.Owner.Stats.Speed * Time.deltaTime;
            rb.MovePosition(transform.position);
            transform.Rotate(RotationSpeed * Time.deltaTime);
        }
    }
    protected virtual void OnTriggerEnter2D(Collider2D Other)
    {
        EnemyStats enemyStats = Other.GetComponent<EnemyStats>();
        BreakableProps props = Other.GetComponent<BreakableProps>();

        //Only collide with enemies or breakable stuff
        if(enemyStats)
        {
            //If there is an owner, and the damage source is set to owner,
            //we will calculate knockback using the owner instead of the projectile
            Vector3 Source = damageSource == DamageSource.owner && Owner ? Owner.transform.position : transform.position;

            //Deals damage
            enemyStats.TakeDamage(GetDamage(), Source);

            //Get the weapon's stats
            Weapon.Stats stats = weapon.GetStats();

            weapon.ApplyBuffs(enemyStats); //Apply all assigned buffs to the target

            //Reduce the piercing value, and destroy the projectile if it runs out of piercing
            piercing--;

            if(stats.HitEffect)
            {
                Destroy(Instantiate(stats.HitEffect, transform.position, Quaternion.identity), 5f);
            }
        }
        else if(props)
        {
            props.TakeDamage(GetDamage());
            piercing--;

            Weapon.Stats stats = weapon.GetStats();
            if(stats.HitEffect)
            {
                Destroy(Instantiate(stats.HitEffect, transform.position, Quaternion.identity), 5f);
            }
        }

        //Destroy this object if it has run out of health from hitting other stuff
        if(piercing <= 0)
        {
            Destroy(gameObject);
        }
    }
}
