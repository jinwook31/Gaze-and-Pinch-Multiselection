using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class MOSTechniqueMicroGestureBase : MOSTechniqueBase
{
    [Header("References")]
    protected Vector3 lastTapPos;

    [Header("Options")]
    public MicroGestureManager microGestureManager;
    public MicroGesetureState microgestureType;


    protected virtual void UpdateObjects(GameObject target)
    {
    }

    protected virtual void SubclassStart()
    {
    }

    protected virtual void SubUpdate()
    {
    }

    // Start is called before the first frame update
    void Start()
    {
        SubclassStart();
        oneEuroFilter = new OneEuroFilter<Vector3>(filterFreq, filterMinCutoff, filterBeta, filterDCutoff);
    }

    // Update is called once per frame
    void Update()
    {
        // Change to Target gesture type if changed during playing
        if (microGestureManager.getTargetGesture() != microgestureType)
            microGestureManager.setTargetGesture(microgestureType);

        //Perform Multiselection
        TechniqueFrame();
        SubUpdate();
    }


    private void TechniqueFrame()
    {
        GameObject isGazingObject = GetGazedObject();

        // Microgesture Event
        if (isGazingObject != null && microGestureManager.getMicroGestureEvent(true, microgestureType))
        {
            UpdateObjects(isGazingObject);
        }
        // Full Release Pinch
        if (pinchManager.isReleasePinchState(true))
        {
            // Unselect All
            unselectAllTargets();
        }
    }


    private void unselectAllTargets()
    {
        GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag("MovableObject");

        foreach (GameObject obj in taggedObjects)
        {
            MovableObject objectStatus = obj.GetComponent<MovableObject>();

            if (objectStatus != null)
            {
                if (objectStatus.objectSelectionState == MovableObject.ObjectSelectionState.Selected)
                {
                    objectStatus.objectSelectionState = MovableObject.ObjectSelectionState.Unselected;
                }
            }
        }
    }
}
