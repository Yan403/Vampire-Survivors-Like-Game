using UnityEngine;

public class PickUp : Sortable
{
    public float LifeSpan = 0.5f;
    protected PlayerStats Target; //If the pickup has a target, then fly towards the target
    protected float Speed; //The speed at which the pickup travels
    Vector2 InitialPosition;
    float InitialOffset;

    //To represent the bobbing animation

    [System.Serializable]
    public struct BobbingAnimation
    {
        public float Frequency;
        public Vector2 Direction;
    }

    public BobbingAnimation bobbingAnimation = new BobbingAnimation { Frequency = 2f, Direction = new Vector2(0, 0.3f) }; 

    [Header("Bonuses")]
    public int Experience;
    public int Health;

    protected override void Start()
    {
        base.Start();
        InitialPosition = transform.position;
        InitialOffset = Random.Range(0, bobbingAnimation.Frequency);
    }
    public virtual void Update()
    {
        if(Target)
        {
            //Move it towards the player and check the distance between
            Vector2 Distance = Target.transform.position - transform.position;
            if(Distance.sqrMagnitude > Speed * Speed * Time.deltaTime)
            {
                transform.position += (Vector3)Distance.normalized * Speed * Time.deltaTime;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        else
        {
            //Handle the animation of the object
            transform.position = InitialPosition + bobbingAnimation.Direction * Mathf.Sin((Time.time + InitialOffset) * bobbingAnimation.Frequency); 
        }
    }

    public virtual bool Collect(PlayerStats Target, float Speed, float LifeSpan = 0f)
    {
        if(!this.Target)
        {
            this.Target = Target;
            this.Speed = Speed;
            if(LifeSpan > 0)
            {
                this.LifeSpan = LifeSpan;
            }

            Destroy(gameObject, Mathf.Max(0.01f, this.LifeSpan));
            return true;
        }

        return false;
    }
    protected virtual void OnDestroy()
    {
        if(!Target)
        {
            return;
        }

        if(Experience != 0)
        {
            Target.IncreaseExperience(Experience);
        }

        if (Health != 0)
        {
            Target.RestoreHealth(Health);
        }
    }
}
