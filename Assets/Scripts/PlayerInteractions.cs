using UnityEngine;
using UnityEngine.InputSystem;
public class Interractions : MonoBehaviour
{
    [SerializeField] float multiplier, boostSpeedTime;
    public InputActionReference interactInputReference;
    float boostingLastTime;
    bool isBoosting;
    GameObject currentInteractableObject;
    void Update()
    {
        if(interactInputReference.action.WasPressedThisFrame() && currentInteractableObject != null)
        {
            isBoosting = true;
            boostingLastTime = Time.time + boostSpeedTime;
            Destroy(currentInteractableObject);
        }
        if(Time.time<boostingLastTime && isBoosting)
        {
            BlueBottle();
        }
        else
        {
            isBoosting = false;
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("BlueBottle"))
        {
            currentInteractableObject = other.gameObject;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if(other.gameObject == currentInteractableObject)
        {
            currentInteractableObject = null;
        }
    }
    void BlueBottle()
    {
        PlayerMovement movementScript = GetComponent<PlayerMovement>();
        movementScript.BoostSpeed(multiplier);
    }
    void OnEnable()
    {
        interactInputReference.action.Enable();
    }
    void OnDisable()
    {
        interactInputReference.action.Disable();
    }
}