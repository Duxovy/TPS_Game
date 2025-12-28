using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
public class Interractions : MonoBehaviour
{
    [SerializeField] float multiplierX, multiplierY, speedBoostTime;
    public InputActionReference interactInputReference;
    float speedBoostingLastTime;
    int currentCoinCount;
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
        if(other.CompareTag("Coin"))
        {
            currentCoinCount++;
            Debug.Log("Coin: " + currentCoinCount);
            Destroy(other.gameObject);
        }
        if(other.CompareTag("Shop"))
        {
            Debug.Log("Entering the Shop");
        }
    }
    void OnTriggerExit(Collider other)
    {
        if(other.gameObject == currentInteractableObject)
        {
            currentInteractableObject = null;
        }
        if(other.CompareTag("Shop"))
        {
            Debug.Log("Exiting the Shop");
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