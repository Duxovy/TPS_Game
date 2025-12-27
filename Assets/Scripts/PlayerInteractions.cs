using UnityEngine;
using UnityEngine.InputSystem;
public class Interractions : MonoBehaviour
{
    [SerializeField] float multiplierX, multiplierY, speedBoostTime;
    public InputActionReference interactInputReference;
    float speedBoostingLastTime;
    bool isSpeedBoosting;
    GameObject currentInteractableObject;
    void Update()
    {
        SpeedBoost();
    }
    void SpeedBoost()
    {
        if(interactInputReference.action.WasPressedThisFrame() && currentInteractableObject != null)
        {
            isSpeedBoosting = true;
            speedBoostingLastTime = Time.time + speedBoostTime;
            Destroy(currentInteractableObject);
        }
        if(Time.time<speedBoostingLastTime && isSpeedBoosting)
        {
            BlueBottle();
        }
        else
        {
            isSpeedBoosting = false;
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("SpeedBoost"))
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
        movementScript.BoostSpeed(multiplierX, multiplierY);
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