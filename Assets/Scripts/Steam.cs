using System;
using UnityEngine;

public class Steam : MonoBehaviour
{
    [SerializeField] float steamPushingMaxForce, steamForceRange;
    [SerializeField] PlayerMovement movementScript;
    bool isInteractingSteam = false;
    void Update()
    {
        if(isInteractingSteam)
        {
            movementScript.SteamPushing(steamPushingMaxForce, steamForceRange);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            isInteractingSteam = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            isInteractingSteam = false;
        }
    }
}