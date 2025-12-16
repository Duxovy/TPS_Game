using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] float lookUpDownAmount, smoothSpeed;
    public InputActionReference lookUpReference, lookDownReference;
    CinemachinePositionComposer cinemachinePosition;
    Vector3 startingOffsets;
    void Start()
    {
        cinemachinePosition=GetComponent<CinemachinePositionComposer>();
        startingOffsets = cinemachinePosition.TargetOffset;
    }
    void Update()
    {
        LookUpDown();
    }
        void LookUpDown()
    {
        Vector3 targetOffset = startingOffsets;
        if(lookUpReference.action.IsPressed())
        {
            targetOffset.y+=lookUpDownAmount;
        }
        else if(lookDownReference.action.IsPressed())
        {
            targetOffset.y-=lookUpDownAmount;
        }
        cinemachinePosition.TargetOffset = Vector3.Lerp(cinemachinePosition.TargetOffset, targetOffset, Time.deltaTime*smoothSpeed);
    }
}
