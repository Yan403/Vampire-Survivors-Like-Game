using UnityEngine;

public class PlayerMovement : Sortable
{
    //Movement
    [HideInInspector]
    public float LastHorizontalVector;
    [HideInInspector]
    public float LastVerticalVector;
    [HideInInspector]
    public Vector2 MoveDir;
    [HideInInspector]
    public Vector2 LastMovedVector;

    // Constants
    private const float DEFAULT_MOVESPEED = 5f; // Set your default move speed here

    //References
    Rigidbody2D rb;
    PlayerStats Player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        Player = GetComponent<PlayerStats>();
        rb = GetComponent<Rigidbody2D>();
        LastMovedVector = new Vector2(1, 0f); //If we don't do this and game starts up and the player doesn't move, the projectile weapon will have no momentum
    }

    // Update is called once per frame
    void Update()
    {
        InputManagement();
    }
    private void FixedUpdate()
    {
        Move();
    }
    void InputManagement()
    {
        if(GameManager.Instance.isGameOver)
        {
            return;
        }

        float MoveX = Input.GetAxisRaw("Horizontal");
        float MoveY = Input.GetAxisRaw("Vertical");

        MoveDir = new Vector2(MoveX, MoveY).normalized;

        if(MoveDir.x != 0)
        {
            LastHorizontalVector = MoveDir.x;
            LastMovedVector = new Vector2(LastHorizontalVector, 0f); //Last moved X
        }
        if(MoveDir.y != 0)
        {
            LastVerticalVector = MoveDir.y;
            LastMovedVector = new Vector2(0f, LastVerticalVector); //Last moved Y
        }

        if(MoveDir.x != 0 && MoveDir.y != 0)
        {
            LastMovedVector = new Vector2(LastHorizontalVector, LastVerticalVector); //While moving
        }
    }
    void Move()
    {
        if (GameManager.Instance.isGameOver)
        {
            return;
        }

        rb.linearVelocity = MoveDir * DEFAULT_MOVESPEED * Player.Stats.MoveSpeed;
    }
}
