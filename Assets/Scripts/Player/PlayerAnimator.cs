using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    //REFERENCES
    Animator anim;
    PlayerMovement pm;
    SpriteRenderer sr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        pm = GetComponent<PlayerMovement>();
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(pm.MoveDir.x != 0  || pm.MoveDir.y != 0)
        {
            anim.SetBool("Move", true);

            SpriteDirectionChecker();
        }
        else
        {
            anim.SetBool("Move", false);
        }
    }
    void SpriteDirectionChecker()
    {
        if(pm.LastHorizontalVector < 0)
        {
            sr.flipX = true;
        }
        else
        {
            sr.flipX = false;
        }
    }
    public void SetAnimatorController(RuntimeAnimatorController c) 
    {
        if(!anim)
        {
            anim = GetComponent<Animator>();
            anim.runtimeAnimatorController = c;
        }
    }
}
