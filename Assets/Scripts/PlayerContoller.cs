using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(TouchingDirections), typeof(Damageable))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpImpulse = 10f;

    TouchingDirections touchingDirections;
    Damageable damageable;
    PlayerSFX playerSFX;

    public float CurrentMoveSpeed
    {
        get
        {
            if (IsMoving && (!touchingDirections.IsOnWall || touchingDirections.IsGrounded))
            {
                if (isRunning)
                {
                    return runSpeed;
                }
                else
                {
                    return walkSpeed;
                }
            }
            else
            {
                //idle 
                return 0;
            }
        }
    }

    Vector2 moveInput;

    [SerializeField]
    private bool _isMoving = false;
    public bool IsMoving
    {
        get
        {
            return _isMoving;
        }

        private set
        {
            _isMoving = value;
            animator.SetBool("isMoving", value);
        }
    }

    [SerializeField]
    private bool _isRunning = false;
    public bool isRunning
    {
        get
        {
            return _isRunning;
        }
        set
        {
            _isRunning = value;
            animator.SetBool("isRunning", value);
        }
    }

    public bool _IsFacingRight = true;
    public bool IsFacingRight
    {
        get { return _IsFacingRight; }
        private set
        {
            if (_IsFacingRight != value)
            {
                //da la vuelta
                transform.localScale *= new Vector2(-1, 1);
            }

            _IsFacingRight = value;
        }
    }

    Rigidbody2D rb;
    Animator animator;

    public void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        touchingDirections = GetComponent<TouchingDirections>();
        damageable = GetComponent<Damageable>();
        playerSFX = GetComponent<PlayerSFX>();
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void FixedUpdate()
    {
        // Si está en knockback (hit stun), no se sobreescribe la velocidad
        if (!damageable.LockVelocity)
        {
            float targetX = moveInput.x * CurrentMoveSpeed;
            float targetY = rb.velocity.y;

            // Evita deslizarse solo hacia atrás al quedarse quieto en el suelo/rampa
            if (!IsMoving && touchingDirections.IsGrounded && Mathf.Abs(rb.velocity.y) < 0.2f)
            {
                targetY = 0f;
            }

            rb.velocity = new Vector2(targetX, targetY);

            // Sonido de pasos al moverse en el suelo
            if (IsMoving && touchingDirections.IsGrounded && Mathf.Abs(targetX) > 0.1f && playerSFX != null)
            {
                playerSFX.PlayStep();
            }
        }

        animator.SetFloat(AnimationStrings.yVelocity, rb.velocity.y);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        // Si murió, no se mueve
        if (!damageable.IsAlive)
        {
            moveInput = Vector2.zero;
            IsMoving = false;
            return;
        }

        moveInput = context.ReadValue<Vector2>();
        IsMoving = moveInput != Vector2.zero;

        SetFacingDirection(moveInput);
    }

    private void SetFacingDirection(Vector2 moveInput)
    {
        if (moveInput.x > 0 && !IsFacingRight)
        {
            //face right
            IsFacingRight = true;
        }
        else if (moveInput.x < 0 && IsFacingRight)
        {
            //face left 
            IsFacingRight = false;
        }
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isRunning = true;
        }
        else if (context.canceled)
        {
            isRunning = false;
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started && touchingDirections.IsGrounded && damageable.IsAlive)
        {
            animator.SetTrigger(AnimationStrings.jump);
            rb.velocity = new Vector2(rb.velocity.x, jumpImpulse);

            if (playerSFX != null)
            {
                playerSFX.PlayJump();
            }
        }
    }

    // Llamar desde tu lógica/animación de ataque o daño
    public void TriggerAttackSFX()
    {
        if (playerSFX != null)
        {
            playerSFX.PlayAttack();
        }
    }

    public void TriggerHurtSFX()
    {
        if (playerSFX != null)
        {
            playerSFX.PlayHurt();
        }
    }
}