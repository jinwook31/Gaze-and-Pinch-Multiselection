using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MOS_semiSwipe : MOSTechniqueSemiSwipeBase
{
    protected override void SubUpdate()
    {
    }

    protected override void SubclassStart()
    {
        //init
        swipeCursor.SetActive(false);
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
