using System;
using NUnit.Framework;
using Unity.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Speed")]
    [SerializeField] float walkingSpeed, runningSpeed, jumpingHeight, animTransitionTime, rotationSpeed4Walk, rotationSpeed4Run, gravity;
    [Header("Jump")]
    [SerializeField] int jumpCount, fallingDistance4Roll, hardFallingDistance;
    [Header("References")]
    public InputActionReference walkingReference, runningReference, jumpingReference;
    [SerializeField] Transform steamPosition;
    bool isWalking, isRunning, isJumping, wasGrounded;
    bool isInterractingSteam = false;
    float targetAnimValue, peakY, fallDistance, height4Steam, steamPushingForce;
    int backupJumpCount;
    CharacterController controller;
    Animator animator;
    Vector2 moveInput;
    Vector3 playerVelocity, move, horizontalMove, finalMove, speedBoost, steamPushingVector;
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        backupJumpCount = jumpCount;
    }
    void Update()
    {
        if(controller.isGrounded && playerVelocity.y<0)
        {
            playerVelocity.y=-2;
        }
        if(!controller.isGrounded && wasGrounded)
        {
            peakY = transform.position.y;
        }
        if(!controller.isGrounded)
        {
            if(transform.position.y > peakY)
            {
                peakY = transform.position.y;
            }
            if(!isInterractingSteam)
            {
                steamPushingForce = 0;
                playerVelocity.y -= gravity * Time.deltaTime;
            }
            else
            {
                playerVelocity.y = 0;
            }
        }
        else
        {
            jumpCount = backupJumpCount;
        }
        if(jumpingReference.action.WasPressedThisFrame() && (controller.isGrounded || jumpCount>0))
        {
            isJumping = true;
        }
        Walk();
        Run();
        if(controller.isGrounded && !wasGrounded)
        {
            fallDistance = peakY-transform.position.y;
            ResetLandingBools();
            animator.SetTrigger("NotJump");
            if(fallDistance>hardFallingDistance)
            {
                animator.SetBool("IsHigh", true);
            }
            else if(fallDistance>fallingDistance4Roll)
            {
                animator.SetBool("IsMid", true);
            }
            else
            {
                animator.SetBool("IsLow", true);
            }
            peakY = transform.position.y;
        }
        Jump();
        finalMove = horizontalMove;
        finalMove.y = playerVelocity.y;
        if(move != Vector3.zero)
        {
            if(isRunning)
            {
                targetAnimValue = 1;
            }
            else
            {
                targetAnimValue = 0.5f;
            }
        }
        else
        {
            targetAnimValue = 0;
        }
        animator.SetFloat("Speed", targetAnimValue, animTransitionTime, Time.deltaTime);
        animator.SetBool("IsGrounded", controller.isGrounded);
        controller.Move(finalMove*Time.deltaTime);
        wasGrounded=controller.isGrounded;
        animator.SetBool("WasGrounded", wasGrounded);
    }
    void Walk()
    {
        moveInput = walkingReference.action.ReadValue<Vector2>();
        move = new Vector3(0, 0, moveInput.x);
        horizontalMove = move*walkingSpeed;
        isWalking = move.magnitude > 0.01;
        if(isWalking)
        {
            Quaternion finalRotation = Quaternion.LookRotation(move, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, finalRotation, rotationSpeed4Walk*Time.deltaTime);
        }
    }
    void Run()
    {
        isRunning = runningReference.action.IsPressed();
        if(isRunning && isWalking)
        {
            horizontalMove = move*runningSpeed;
            Quaternion finalRotation = Quaternion.LookRotation(move, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, finalRotation, rotationSpeed4Run*Time.deltaTime);
        }
    }
    void Jump()
    {
        if(isJumping)
        {
            ResetLandingBools();
            if(jumpCount<backupJumpCount)
            {
                playerVelocity.y = gravity*jumpingHeight/2;
            }
            else
            {
                playerVelocity.y = Mathf.Sqrt(2*gravity*jumpingHeight);
            }
            isJumping = false;
            jumpCount--;
            animator.SetTrigger("Jump");
        }
    }
    void ResetLandingBools()
    {
        animator.SetBool("IsHigh", false);
        animator.SetBool("IsMid", false);
        animator.SetBool("IsLow", false);
    }
    void OnEnable()
    {
        walkingReference.action.Enable();
        runningReference.action.Enable();
        jumpingReference.action.Enable();
    }
    void OnDisable()
    {
        walkingReference.action.Disable();
        runningReference.action.Disable();
        jumpingReference.action.Disable();
    }
    public void BoostSpeed(float multiplierX, float multiplierY) // PlayerInteractions icin
    {
        speedBoost = new Vector3(0,playerVelocity.y*(multiplierY-1) , (multiplierX-1)*walkingSpeed*move.z);
        controller.Move(speedBoost*Time.deltaTime);
    }
    public void SteamPushing(float steamPushingMaxForce, float steamForceRange)
    {
        height4Steam = transform.position.y-steamPosition.position.y;
        steamPushingForce += steamPushingMaxForce*(1-height4Steam/steamForceRange)*Time.deltaTime;
        steamPushingVector = new Vector3(0, steamPushingForce, 0);
        controller.Move(steamPushingVector);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Steam"))
        {
            isInterractingSteam = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Steam"))
        {
            isInterractingSteam = false;
        }
    }
}