using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandAreaPoint : MonoBehaviour
{
    private bool isPointEnabled;
    private Vector3 lastHandPos;

    [Header("1€ Filter On Hands")]
    public bool use1EuroFilter;
    public float filterFreq;
    public float filterMinCutoff;
    public float filterBeta;
    public float filterDCutoff;
    protected OneEuroFilter<Vector3> oneEuroFilter;


    [Header("Technique Settings")]
    public HandManager handMng;
    public bool useAcceleration;
    public bool useVisualAngleAcc;
    
    public float movementMultiplier;
    public float movementAcceleration;
    public float inSquareMultiplier;
    public float accelerationClamp;

    public bool fix2DPlane;


    // Start is called before the first frame update
    void Start()
    {
        isPointEnabled = false;
        oneEuroFilter = new OneEuroFilter<Vector3>(filterFreq, filterMinCutoff, filterBeta, filterDCutoff);
    }

    // Update is called once per frame
    void Update()
    {
        if (isPointEnabled)
        {
            // Visual Angle에 따라 움직이게!
            moveVisualAngle();
        }
        else
        {
            gameObject.transform.position = Vector3.zero;
        }
    }

    private void moveVisualAngle()
    {
        GameObject obj = gameObject;

        // Get Hand Position
        Vector3 handPos = handMng.GetMainHandAnchor().position;
        if (use1EuroFilter){
            handPos = oneEuroFilter.Filter(handPos);
        }

        Vector3 handMovement = handPos - lastHandPos;
        lastHandPos = handPos;


        // Movement Logic
        Vector3 clampedAccHandMovement;
        if(useVisualAngleAcc)
        {  
            // Apply acceleration (visual angle)
            Vector3 EyePoint = Camera.main.transform.position; //camera

            float EyeObjectDelta = Vector3.Distance(obj.transform.position, EyePoint);
            float EyeHandDelta = Vector3.Distance(handPos, EyePoint);
            float VisualAngleGain = EyeObjectDelta / EyeHandDelta;    //EyeObjectDelta / EyeHandDelta

            clampedAccHandMovement = handMovement * VisualAngleGain;  // handMovement * VisualAngleGain
        }
        else
        {
            // Apply normal acceleration
            Vector3 SignedPowMovement = new Vector3(Mathf.Pow(handMovement.x*inSquareMultiplier, 2) * Mathf.Sign(handMovement.x) * movementAcceleration,
                                                Mathf.Pow(handMovement.y*inSquareMultiplier, 2) * Mathf.Sign(handMovement.y) * movementAcceleration,
                                                Mathf.Pow(handMovement.z*inSquareMultiplier, 2) * Mathf.Sign(handMovement.z) * movementAcceleration);
        
            Vector3 clampedPowMovement = new Vector3(Mathf.Clamp(SignedPowMovement.x, -accelerationClamp, accelerationClamp),
                                                    Mathf.Clamp(SignedPowMovement.y, -accelerationClamp, accelerationClamp),
                                                    Mathf.Clamp(SignedPowMovement.z, -accelerationClamp, accelerationClamp));

            clampedAccHandMovement = handMovement * movementMultiplier + clampedPowMovement;
        }

        // Remove movement along Z-axis
        if(fix2DPlane)
            clampedAccHandMovement.z = 0f;

        // Apply Movement
        float distToObject = Vector3.Distance(GlobalGazeInfo.GazeOrigin, obj.transform.position);
        if (useAcceleration){
            obj.transform.position += clampedAccHandMovement;
        }else{
            if (distToObject <= 1f){
                obj.transform.position += handMovement;
            }else{
                obj.transform.position += handMovement * distToObject;
            }
        }
    }

    public GameObject getHandSyncPosition()
    {
        return gameObject;
    }

    public void setHandSyncPoint(bool status)
    {
        isPointEnabled = status;

        if (isPointEnabled)
        {
            lastHandPos = handMng.GetMainHandAnchor().position;
        }
    }

    public void setHandSyncInitPoint(Vector3 position)
    {
        gameObject.transform.position = position;
    }
}
