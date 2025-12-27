using System;
using UnityEngine;

public class Steam : MonoBehaviour
{
    [SerializeField] float steamPushingMaxForce, steamForceRange;
    [SerializeField] PlayerMovement movementScript;
    bool isInterractingSteam = false;
    void Update()
    {
        if(isInterractingSteam)
        {
            movementScript.SteamPushing(steamPushingMaxForce, steamForceRange);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            isInterractingSteam = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            isInterractingSteam = false;
        }
    }
}
