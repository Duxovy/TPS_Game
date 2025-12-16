using UnityEngine;
using UnityEngine.InputSystem;

public class Attack : MonoBehaviour
{
    [SerializeField] float shuriken1Range, shuriken1Speed, weaponsSpawnOffsetY, weaponsSpawnOffsetForward;
    [SerializeField] Transform shuriken1Transform;
    public InputActionReference defaultAttackInput;
    private Vector3 shuriken1TargetPosition;
    Vector3 weaponsStartPosition;
    private bool isAttacking = false;
    bool isDefaultAttack;
    void Update()
    {
        if(defaultAttackInput.action.WasPressedThisFrame() && !isAttacking)
        {
            PrepareAttack();
        }
        if(isAttacking)
        {
            MoveShuriken();
        }
        
    }
    void PrepareAttack()
    {   
        if(transform.eulerAngles.y<30 || transform.eulerAngles.y>150)
        {
            isAttacking = true;
            if(transform.eulerAngles.y<30)
        {
            weaponsStartPosition = transform.position + Vector3.up*weaponsSpawnOffsetY + Vector3.forward*weaponsSpawnOffsetForward;
        }
        if(transform.eulerAngles.y>150)
        {
            weaponsStartPosition = transform.position + Vector3.up*weaponsSpawnOffsetY - Vector3.forward*weaponsSpawnOffsetForward;
        }
        shuriken1Transform.position = weaponsStartPosition;
        shuriken1Transform.gameObject.SetActive(true);
        if(transform.eulerAngles.y<30)
        {
            shuriken1TargetPosition = weaponsStartPosition + Vector3.forward*shuriken1Range;
        }
        if(transform.eulerAngles.y>150)
        {
            shuriken1TargetPosition = weaponsStartPosition - Vector3.forward*shuriken1Range;
        }
        }
    }
    void MoveShuriken()
    {
        shuriken1Transform.position = Vector3.MoveTowards(shuriken1Transform.position, shuriken1TargetPosition, shuriken1Speed*Time.deltaTime);
        if(Vector3.Distance(shuriken1Transform.position, shuriken1TargetPosition)<0.1)
        {
            isAttacking = false;
            shuriken1Transform.gameObject.SetActive(false);
        }
    }
}