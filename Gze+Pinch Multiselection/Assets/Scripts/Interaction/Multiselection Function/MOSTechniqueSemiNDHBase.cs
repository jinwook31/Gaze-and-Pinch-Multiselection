using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MOSTechniqueSemiNDHBase : MOSTechniqueBase
{
    private bool isNDHTriggered = false;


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
        TechniqueFrame();
        SubUpdate();
    }


    private void TechniqueFrame()
    {
        if (pinchManager.isSemiPinchState(true))
        {
            GameObject isGazingObject = GetGazedObject();

            if (pinchManager.isPinchState(false))
            {
                if (isGazingObject != null && !isNDHTriggered)
                {
                    UpdateObjects(isGazingObject);
                    isNDHTriggered = true;
                }
            }else{
                isNDHTriggered = false;
            }
        }

        // DH Full Release Pinch
        else if (pinchManager.isReleasePinchState(true))
        {
            // Unselect All
            unselectAllTargets();
            isNDHTriggered = false;
        }

        // DH Pinch
        else
        {
            isNDHTriggered = false;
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

