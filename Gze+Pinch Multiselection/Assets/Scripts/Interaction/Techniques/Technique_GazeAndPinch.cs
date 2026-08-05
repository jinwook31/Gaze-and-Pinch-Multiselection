using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Technique_GazeAndPinch : TechniqueGazeBase
{
    public GameObject ray;
    private float distToObject;
    private LineRenderer lineRenderer;
    private bool isExtendingRay = true;

    [Header("References")]
    public MultiselectionGrouper grouper;

    [Header("Technique Settings")]
    public float extendTime;
    public bool useAcceleration;
    public bool useVisualAngleAcc;
    public float movementMultiplier;
    public float movementAcceleration;
    public float inSquareMultiplier;
    public float accelerationClamp;

    [Header("Group Object Visualization")]
    public bool mergeObjectsWhenDrag;
    public bool useRay;


    protected override void SubclassStart()
    {
        overrideDontHighlight = false;
        
        lineRenderer = ray.GetComponent<LineRenderer>();
        lineRenderer.widthMultiplier = 0.002f;
        lineRenderer.positionCount = 2;
    }


    protected override void UpdateObjects()
    {
        GameObject obj = grouper.getIsMergedState() ? grouper.retreiveMergedGrouper() : null;
        if (obj == null) return;

        // Get Pinch Position
        Vector3 pinchPos = GetPinchPosition();
        if (use1EuroFilter){
            pinchPos = oneEuroFilter.Filter(pinchPos);
        }
        Vector3 handMovement = pinchPos - lastPinchPos;
        lastPinchPos = pinchPos;

        // Movement Logic
        Vector3 clampedAccHandMovement;
        if(useVisualAngleAcc)
        {  
            // Apply acceleration (visual angle)
            Vector3 EyePoint = Camera.main.transform.position; //camera

            float EyeObjectDelta = Vector3.Distance(obj.transform.position, EyePoint);
            float EyeHandDelta = Vector3.Distance(pinchPos, EyePoint);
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

        // Apply Movement
        distToObject = Vector3.Distance(GlobalGazeInfo.GazeOrigin, obj.transform.position);
        if (useAcceleration){
            obj.transform.position += clampedAccHandMovement;
        }else{
            if (distToObject <= 1f){
                obj.transform.position += handMovement;
            }else{
                obj.transform.position += handMovement * distToObject;
            }
        }

        // Ray Visualization 
        if(useRay){
            if (mergeObjectsWhenDrag || grouper.mergedObjectCount() == 1)
            {
                if (isExtendingRay)
                {
                    StartCoroutine(ExtendLine(obj));
                }
                else
                {
                    lineRenderer.SetPosition(0, handManager.GetMainThumbTip().position);
                    GameObject endPoint = obj;
                    lineRenderer.SetPosition(1, endPoint.transform.position);
                }
            }
            else
            {
                // Individual line drawing when MOS (Visually too promiscuous..)
                // Currently No Line!
                lineRenderer.SetPosition(0, handManager.GetMainThumbTip().position);
                lineRenderer.SetPosition(1, handManager.GetMainThumbTip().position);
            }
        }
    }

    // Extend length of line from 0 until it reaches the object over time
    private IEnumerator ExtendLine(GameObject endPoint)
    {
        float elapsedTime = 0;
        while (elapsedTime < extendTime)
        {
            Vector3 start = handManager.GetMainThumbTip().position;
            GameObject endObj = endPoint;
            Vector3 end = endObj.transform.position;
            lineRenderer.SetPosition(0, start);
            lineRenderer.SetPosition(1, Vector3.Lerp(start, end, (elapsedTime / extendTime)));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        isExtendingRay = false;
    }

    protected override void StartPinch()
    {
        ray.SetActive(true);
        overrideDontHighlight = true;
        isExtendingRay = true;

        oneEuroFilter = new OneEuroFilter<Vector3>(filterFreq, filterMinCutoff, filterBeta, filterDCutoff);
        lastPinchPos = GetPinchPosition();

        grouper.mergeDragObjects(mergeObjectsWhenDrag);
    }

    protected override void EndPinch()
    {
        ray.SetActive(false);
        overrideDontHighlight = false;
        isExtendingRay = true;

        grouper.releaseMergedObjects(mergeObjectsWhenDrag);
    }

    private void OnDisable()
    {
        if (ray != null)
            ray.SetActive(false);
    }
}


