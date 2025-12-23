using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
public class Attack : MonoBehaviour
{
    [Header("General Settings")]
    [SerializeField] float weaponsSpawnOffsetY, weaponsSpawnOffsetForward, weaponsSpinSpeed;
    [Header("Shuriken 1 Settings")]
    [SerializeField] float shuriken1Speed, shuriken1CooldownTime;
    [SerializeField] int maxShuriken1Count;
    [SerializeField] Transform shuriken1Transform;
    [Header("Shuriken 8 Settings")]
    [SerializeField] float shuriken8Range, shuriken8Speed, shuriken8CooldownTime;
    [SerializeField] int maxShuriken8Count;
    [SerializeField] Transform shuriken8Transform;
    public InputActionReference defaultAttackInput, UpRightShotInput, DownShotInput, RightArrowInput, LeftArrowInput;
    Vector3 weaponsStartPosition, shuriken8TargetPosition, currentShuriken1Velocity, weaponMoveDirection;
    LayerMask layerMask = -1;
    float startingVelocityY4Shuriken1, shuriken1NextAttackTime, shuriken8NextAttackTime;
    float gravity = 9.81f;
    bool isDefaultAttacking, isAngledShot;
    int currentShuriken1Count, currentShuriken8Count;
    void Awake()
    {
        currentShuriken1Count = maxShuriken1Count;
        currentShuriken8Count = maxShuriken8Count;
    }
    void WeaponsStartPosition()
    {
        if(transform.eulerAngles.y<30)
        {
            weaponsStartPosition = transform.position + Vector3.up*weaponsSpawnOffsetY + Vector3.forward*weaponsSpawnOffsetForward;
        }
        if(transform.eulerAngles.y>150)
        {
            weaponsStartPosition = transform.position + Vector3.up*weaponsSpawnOffsetY - Vector3.forward*weaponsSpawnOffsetForward;
        }
    }
    void Update()
    {
        if(defaultAttackInput.action.WasPressedThisFrame() && !isDefaultAttacking && !DownShotInput.action.IsPressed() && !(transform.eulerAngles.y<30 && UpRightShotInput.action.IsPressed() && RightArrowInput.action.IsPressed()) && !(transform.eulerAngles.y>150 && UpRightShotInput.action.IsPressed() && LeftArrowInput.action.IsPressed()))
        {
            if(currentShuriken8Count==0)
            {
                shuriken8NextAttackTime = Time.time + shuriken8CooldownTime;
            }
            if(currentShuriken8Count>0)
            {
                PrepareDefaultAttack();
            }
            else if(Time.time>shuriken8NextAttackTime)
            {
                currentShuriken8Count = maxShuriken8Count;
                currentShuriken8Count++;
            }
            currentShuriken8Count--;
        }
        if(isDefaultAttacking)
        {
            DefaultMoveShuriken();
        }
        if(defaultAttackInput.action.WasPressedThisFrame() && !isAngledShot && ((transform.eulerAngles.y<30 && RightArrowInput.action.IsPressed()) || (transform.eulerAngles.y>150 && LeftArrowInput.action.IsPressed())))
        {
            if(currentShuriken1Count==0)
            {
                shuriken1NextAttackTime = Time.time + shuriken1CooldownTime;
            }
            if(currentShuriken1Count>0)
            {
                PrepareAngledShot();
            }
            else if(Time.time>shuriken1NextAttackTime)
            {
                currentShuriken1Count = maxShuriken1Count;
                currentShuriken1Count++;
            }
            currentShuriken1Count--;
        }
        if(isAngledShot)
        {
            MoveAngledShot();
        }
    }
    // DefaultAttack:
        // V + UpRightShotInput = 90 degree
        //    Looking Right:
        //    V = 0 degree
        //    Looking Left:
        //    V = 180 degree
    void PrepareDefaultAttack()
    {   
        if(transform.eulerAngles.y<30 || transform.eulerAngles.y>150)
        {
            isDefaultAttacking = true;
            WeaponsStartPosition();
            shuriken8Transform.position = weaponsStartPosition;
            shuriken8Transform.gameObject.SetActive(true);
            if(UpRightShotInput.action.IsPressed())
            {
                shuriken8Transform.rotation = Quaternion.Euler(0, 0, 90);
                shuriken8TargetPosition = weaponsStartPosition + Vector3.up*shuriken8Range;
            }
            else
            {
                shuriken8Transform.rotation = Quaternion.Euler(90, 0, 90);
                if(transform.eulerAngles.y<30)
                {
                    shuriken8TargetPosition = weaponsStartPosition + Vector3.forward*shuriken8Range;
                }
                if(transform.eulerAngles.y>150)
                {
                    shuriken8TargetPosition = weaponsStartPosition - Vector3.forward*shuriken8Range;
                }
            }
        }
    }
    void DefaultMoveShuriken()
    {
        float shuriken8StepDistance = shuriken8Speed*Time.deltaTime;
        if(transform.eulerAngles.y<30)
        {
            weaponMoveDirection = Vector3.forward;
        }
        else
        {
            weaponMoveDirection = -Vector3.forward;
        }
        if(Physics.Raycast(shuriken8Transform.position, weaponMoveDirection, out RaycastHit hit, shuriken8StepDistance, layerMask))
        {
            shuriken8Transform.position = hit.point;
            shuriken8Transform.gameObject.SetActive(false);
            return;
        }
        shuriken8Transform.position = Vector3.MoveTowards(shuriken8Transform.position, shuriken8TargetPosition, shuriken8StepDistance);
        if(Vector3.Distance(shuriken8Transform.position, shuriken8TargetPosition)<0.1)
        {
            isDefaultAttacking = false;
            shuriken8Transform.gameObject.SetActive(false);
        }
    }
    void PrepareAngledShot()
    {
        if(transform.eulerAngles.y<30 || transform.eulerAngles.y>150)
        {
            // AngledShot:  
                //    Looking Right:
                //    V + UpRigthShotInput + RightArrowInput = 45 degre
                //    V + DownShotInput + RightArrowInput = 315 degree
                    
                //    Looking Left:
                //    V + UpRightShotInput + LeftArrowInput = 135 degree
                //    V + DownShotInput + LeftArrowInput = 225 degree 

            isAngledShot=true;
            WeaponsStartPosition();
            shuriken1Transform.position = weaponsStartPosition;
            shuriken1Transform.rotation = Quaternion.Euler(0, 0, 90);
            shuriken1Transform.gameObject.SetActive(true);
            if(DownShotInput.action.IsPressed() && !UpRightShotInput.action.IsPressed() && ((transform.eulerAngles.y<30 && RightArrowInput.action.IsPressed() && !LeftArrowInput.action.IsPressed()) || (transform.eulerAngles.y>150 && LeftArrowInput.action.IsPressed() && !RightArrowInput.action.IsPressed())))
            { // 315, 225 degrees
                startingVelocityY4Shuriken1 = -shuriken1Speed;
            }
            if(UpRightShotInput.action.IsPressed() && !DownShotInput.action.IsPressed() && ((transform.eulerAngles.y<30 && RightArrowInput.action.IsPressed() && !LeftArrowInput.action.IsPressed()) || (transform.eulerAngles.y>150 && LeftArrowInput.action.IsPressed() && !RightArrowInput.action.IsPressed())))
            { // 45, 135 degrees
                startingVelocityY4Shuriken1 = shuriken1Speed;
            }
            if(transform.eulerAngles.y<30)
            {
                currentShuriken1Velocity = Vector3.forward*shuriken1Speed + Vector3.up*startingVelocityY4Shuriken1;
            }
            else
            {
                currentShuriken1Velocity = Vector3.forward*shuriken1Speed*-1 + Vector3.up*startingVelocityY4Shuriken1;
            }
        }
    }
    void MoveAngledShot()
    {
        currentShuriken1Velocity.y -= gravity*Time.deltaTime;
        Vector3 shuriken1NextPosition = shuriken1Transform.position + (currentShuriken1Velocity*Time.deltaTime);
        float shuriken1StepDistance = Vector3.Distance(shuriken1Transform.position, shuriken1NextPosition);
        if(Physics.Raycast(shuriken1Transform.position, currentShuriken1Velocity.normalized, out RaycastHit hit, shuriken1StepDistance, layerMask))
        {
            shuriken1Transform.position = hit.point;
            isAngledShot = false;
            shuriken1Transform.gameObject.SetActive(false);
            return;
        }
        shuriken1Transform.position = shuriken1NextPosition;
        shuriken1Transform.Rotate(Vector3.up*weaponsSpinSpeed*Time.deltaTime, Space.Self);
    }
}