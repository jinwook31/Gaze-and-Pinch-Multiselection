using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MOS_semiDwell : MOSTechniqueSemiDwellBase
{
    protected override void SubUpdate()
    {
    }

    protected override void SubclassStart()
    {
        
    }

    protected override void UpdateObjects(GameObject target)
    {
        MovableObject objectStatus = target.GetComponent<MovableObject>();

        if (objectStatus.objectSelectionState == MovableObject.ObjectSelectionState.Selected)
        {
            objectStatus.objectSelectionState = MovableObject.ObjectSelectionState.Gazed;
        }
        else
        {
            objectStatus.objectSelectionState = MovableObject.ObjectSelectionState.Selected;
        }
    } 
}
