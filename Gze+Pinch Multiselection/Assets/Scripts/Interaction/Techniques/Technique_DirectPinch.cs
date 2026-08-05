using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Technique_DirectPinch : TechniqueBase
{
    private Vector3 lastPinchPos;
    private int unpinchFrameCount = 0;
    private MovableObject hoveredObj;


    private void OnEnable()
    {
    }

    private void OnDisable()
    {
    }

    void Update()
    {
        UpdateObjects();
    }

    private void UpdateObjects()
    {
        OVRHand pinchHand = handManager.GetOVRMainHand();
        bool isHighConfidence = pinchHand.GetFingerConfidence(OVRHand.HandFinger.Index) == OVRHand.TrackingConfidence.High &&
                                pinchHand.GetFingerConfidence(OVRHand.HandFinger.Thumb) == OVRHand.TrackingConfidence.High &&
                                pinchHand.IsTracked;
        
        bool isPinching = pinchHand.GetFingerIsPinching(OVRHand.HandFinger.Index);

        Vector3 posBetweenTips = (handManager.GetMainThumbTip().position + handManager.GetMainIndexTip().position) / 2;

        // Get sphere collider
        if(hoveredObj == null)
            hoveredObj = checkIsHovering(posBetweenTips);
        bool isHovering = (hoveredObj != null) ? true : false;


        if (!isHighConfidence || hoveredObj == null)
            return; // Don't do anything if confidence is not high

        if (hoveredObj.objectMovingState == MovableObject.ObjectMovingState.Released)
        {
            if (isHovering)
            {
                if (isPinching && !pinchedLastFrame)
                {
                    // Start dragging                    
                    hoveredObj.objectMovingState = MovableObject.ObjectMovingState.Dragging;
                    oneEuroFilter = new OneEuroFilter<Vector3>(filterFreq, filterMinCutoff, filterBeta, filterDCutoff);
                    lastPinchPos = GetPinchPosition();
                }
            }
        }
        else if (hoveredObj.objectMovingState == MovableObject.ObjectMovingState.Dragging)
        {
            if (isPinching)
            {
                unpinchFrameCount = 0;

                // Move object relative to pinch position movement
                Vector3 pinchPos = GetPinchPosition();
                if (use1EuroFilter)
                {
                    pinchPos = oneEuroFilter.Filter(pinchPos);
                }

                hoveredObj.transform.position += pinchPos - lastPinchPos;
                lastPinchPos = pinchPos;
            }
            else
            {
                unpinchFrameCount++;
                if (unpinchFrameCount > framesBeforeUnpinch)
                {
                    // End dragging
                    unpinchFrameCount = 0;

                    hoveredObj.objectMovingState = MovableObject.ObjectMovingState.Released;
                    hoveredObj = null;
                }
            }
        }

        pinchedLastFrame = isPinching;
    }

    private MovableObject checkIsHovering(Vector3 posBetweenTips){
        GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag("MovableObject");

        foreach (GameObject obj in taggedObjects){
            MovableObject objectStatus = obj.GetComponent<MovableObject>();

            if (objectStatus != null){
                SphereCollider sphereCollider = objectStatus.GetComponent<SphereCollider>();
                float sphereColliderWorldRadius = sphereCollider.radius * objectStatus.transform.localScale.x;
                bool isHovering = Vector3.Distance(objectStatus.transform.position, posBetweenTips) < sphereColliderWorldRadius;

                if(isHovering){
                    return objectStatus;
                }
            }
        }

        return null;
    }
}
