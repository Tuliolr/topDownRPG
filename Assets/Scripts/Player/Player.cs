using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;


public enum Status
{
    Idle,
    Walk,
    Attack,
    Die, 
    Hurt
}
public class Player : MonoBehaviour
{

    [Header("Dependencies")]
    public PlayerInput playerInput;
    public Rigidbody2D rigidbody2D;
    public ManagerAnimation managerAnimation;

     [Header("Status")]
    public Status status;

    [Header("Physics")]
    public float speed;

    [Header("Attack")]
    public float elapseAttack;
    public float durationAttack = 0.6f;
    private Vector2 movementInput;

    private static Player instance;
    public static Player Instance
     { 
        get { return instance; } 
    }
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        instance = this;
        
       playerInput.OnAttackEvent += playerInput_OnAttackEvent;          
    }

  
    // Start is called before the first frame update
    void Start()
    {
        // rigidbody2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        movementInput = playerInput.GetInputMovement();
        if (status == Status.Attack)
        {
            Attack();
        }
        
    } 

    private void FixedUpdate()
    {
        OnMove();
        SetLastMove();
        
    }

    private void LateUpdate()
    {
        if (status != Status.Attack)

            if(movementInput != Vector2.zero)
            {
                AnimationOnMove();
            }
            else
            {
                AnimationOnIdle();
            }
    }

      private void playerInput_OnAttackEvent()
    {
        if (status != Status.Attack )
        {
            ChangeStatus(Status.Attack);
            rigidbody2D.velocity = Vector2.zero;
            elapseAttack = durationAttack;
            AnimationAttack(true);
           
        }
       
    }

    private void Attack()
    {
        elapseAttack -= Time.deltaTime;
        if (elapseAttack <= 0)
        {
            DisableAttack();
        }
    }      

    private void DisableAttack()
    {
        AnimationAttack(false);
        elapseAttack = durationAttack;
        ChangeStatus(Status.Idle);
    } 

    private void OnMove()
    {
        if(rigidbody2D != null)
        {
            if (status != Status.Attack)
            {
               
               rigidbody2D.velocity = movementInput * speed;
            }
            else
            {
                rigidbody2D.velocity = Vector2.zero;
            }
             
        }
    }

    private void SetLastMove()
    {
        if (movementInput.x != 0 || movementInput.y != 0)
        {
            managerAnimation.SetFloat("xLastMove", MathF.Round(movementInput.x));
            managerAnimation.SetFloat("yLastMove", MathF.Round(movementInput.y));
        }
    }

    private void ChangeStatus(Status value)
    {
        status = value;
    }

    private void AnimationOnMove()
    {
        if(managerAnimation != null)
        {
            managerAnimation.SetBool("isMove", true);
            managerAnimation.SetFloat("xMovement", (rigidbody2D.velocity.x));
            managerAnimation.SetFloat("yMovement", (rigidbody2D.velocity.y));
        }
      
    }



     private void AnimationOnIdle()
    {
        if(managerAnimation != null)
        {   
            managerAnimation.SetBool("isMove", false);
         }
    }

    private void AnimationAttack( bool isAttack)
    {
        managerAnimation.SetBool("isAttack", isAttack);

    }
}
