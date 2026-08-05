using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MOS_semiSwipeParallel : MOSTechniqueSemiSwipeBase
{
    private GameObject firstAnchor;
    public GameObject volumeCursor;

    protected override void SubUpdate()
    {
        if (firstAnchor != null)
        {
            if (pinchManager.isReleasePinchState(true))
                removeVolumeCursor();
            
            if (pinchManager.isPinchState(true))
                removeVolumeCursor();

            updateVolumeCursor();  // Update cursor status with Gaze Location
        }
        else if (firstAnchor == null)
        {
            removeVolumeCursor();
        }
    }

    protected override void SubclassStart()
    {
        //init
        swipeCursor.SetActive(false);
        firstAnchor = null;
    }

    protected override void UpdateObjects(GameObject target)
    {
        MovableObject objectStatus = target.GetComponent<MovableObject>();

        // First Swipe
        if (firstAnchor == null)
        {
            visualizeVolumeCursor(target);
            objectStatus.objectSelectionState = MovableObject.ObjectSelectionState.Selected;
        }
        else if (firstAnchor == target)
        {
            firstAnchor = null;
            objectStatus.objectSelectionState = MovableObject.ObjectSelectionState.Gazed;
        }

        // Second Swipe
        else
        {
            // Group all objects in the area
            groupTargetsInArea();

            // Set to init
            removeVolumeCursor();
        }
    }

    private void visualizeVolumeCursor(GameObject target)
    {
        volumeCursor.SetActive(true);
        firstAnchor = target;
        volumeCursor.GetComponent<volumeCursor>().enableCursor(firstAnchor);
    }

    private void removeVolumeCursor()
    {
        firstAnchor = null;
        volumeCursor.GetComponent<volumeCursor>().disableCursor();
        volumeCursor.SetActive(false);
    }

    private void updateVolumeCursor()
    {
        volumeCursor.GetComponent<volumeCursor>().updateCursor(GetGazedObject());
    }

    private void groupTargetsInArea()
    {
        Collider[] selected = volumeCursor.GetComponent<volumeCursor>().getSelectedGroup();

        foreach (Collider obj in selected)
        {
            MovableObject objectStatus = obj.GetComponent<MovableObject>();
            if (objectStatus != null)
            {
                objectStatus.objectSelectionState = MovableObject.ObjectSelectionState.Selected;
            }
        }
    }


    protected override void setCursorColor(GameObject curGazeObj)
    {
        Transform ball = swipeCursor.transform.GetChild(0);

        MovableObject objectStatus = curGazeObj.GetComponent<MovableObject>();
        if (objectStatus.objectSelectionState == MovableObject.ObjectSelectionState.Selected)
        {
            ball.GetComponent<Outline>().OutlineColor = Color.white;
            ball.GetComponent<Renderer>().material.color = Color.white;

            Renderer[] renderers = ball.GetComponentsInChildren<Renderer>();
            foreach (Renderer r in renderers)
                r.material.color = Color.white;
        }
        else
        {
            ball.GetComponent<Outline>().OutlineColor = Color.green;
            ball.GetComponent<Renderer>().material.color = Color.green;

            Renderer[] renderers = ball.GetComponentsInChildren<Renderer>();
            foreach (Renderer r in renderers)
                r.material.color = Color.green;
        }
    }
}
