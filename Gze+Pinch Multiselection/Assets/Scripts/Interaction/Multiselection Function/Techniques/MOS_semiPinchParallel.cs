using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MOS_semiPinchParallel : MOSTechniqueSemiPinchBase
{
    private GameObject firstAnchor;
    
    [Header("Volume Selection Options")]
    public HandRay handRay;
    public HandAreaPoint handAreaPoint;

    public GameObject volumeCursor;

    protected override void SubUpdate()
    {
        if (firstAnchor != null)
        {
            if (pinchManager.isReleasePinchState(true))
                removeVolumeCursor();

            //if (pinchManager.isPinchState(true))
                //removeVolumeCursor();

            updateVolumeCursor();  // Update cursor status with Gaze Location
        }
        else if (firstAnchor == null)
        {
            removeVolumeCursor();
        }


        // Hand Ray Options (Not in use - ray)
        /**
        if (isHandArea && isVolumeEnabled)
        {
            handRay.setRayOriginPosition(handManager.GetMainSemiPalmRayPos());
            handRay.setRayColor(Color.blue);
            handRay.activateHandRay();
        }
        else
        {
            handRay.deactivateHandRay();
        }
        **/
    }

    protected override void SubclassStart()
    {
        //init
        firstAnchor = null;
    }

    protected override void UpdateObjects(GameObject target, bool isSemiPinch)
    {
        //MovableObject objectStatus = target.GetComponent<MovableObject>();

        if (isSemiPinch)
        {
            if (firstAnchor == null)
            {
                visualizeVolumeCursor(target);
                //objectStatus.objectSelectionState = MovableObject.ObjectSelectionState.Selected;
            }
        }
        else
        {
            if (firstAnchor != null || isHandArea)
            {
                // Group all objects in the area
                groupTargetsInArea();

                // Set to init
                removeVolumeCursor();
            }
        }
    }

    private void visualizeVolumeCursor(GameObject target)
    {
        isVolumeEnabled = true;
        volumeCursor.SetActive(true);
        firstAnchor = target;
        volumeCursor.GetComponent<volumeCursor>().enableCursor(firstAnchor);

        // Set Hand Area Point to first anchor
        handAreaPoint.setHandSyncPoint(true);
        handAreaPoint.setHandSyncInitPoint(firstAnchor.transform.position);
    }

    protected override void interruptVolumeCursor()
    {
        isVolumeEnabled = false;
        //firstAnchor.GetComponent<MovableObject>().objectSelectionState = MovableObject.ObjectSelectionState.Unselected;
        firstAnchor = null;
        volumeCursor.GetComponent<volumeCursor>().disableCursor();
        volumeCursor.SetActive(false);

        // Disable Hand Area Point
        handAreaPoint.setHandSyncPoint(false);
    }

    private void removeVolumeCursor()
    {
        isVolumeEnabled = false;
        firstAnchor = null;
        volumeCursor.GetComponent<volumeCursor>().disableCursor();
        volumeCursor.SetActive(false);

        // Disable Hand Area Point
        handAreaPoint.setHandSyncPoint(false);
    }

    private void updateVolumeCursor()
    {
        if(isHandArea)
            //volumeCursor.GetComponent<volumeCursor>().updateCursor(handRay.getHandRayObject());
            volumeCursor.GetComponent<volumeCursor>().updateCursor(handAreaPoint.getHandSyncPosition());
        else
            volumeCursor.GetComponent<volumeCursor>().updateCursor(GetGazedObject());
    }


    private void groupTargetsInArea()
    {
        Collider[] selected = volumeCursor.GetComponent<volumeCursor>().getSelectedGroup();

        if (selected == null) return;

        foreach (Collider obj in selected)
        {
            MovableObject objectStatus = obj.GetComponent<MovableObject>();
            if (objectStatus != null)
            {
                objectStatus.objectSelectionState = MovableObject.ObjectSelectionState.Selected;
            }
        }
    }
}
