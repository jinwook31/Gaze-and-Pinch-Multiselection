using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MOSTechniqueSemiSwipeBase : MOSTechniqueBase
{
    [Header("References")]
    public GameObject swipeCursor;
    protected Vector3 lastSemiPinchPos;
    public bool setCursorRight = true;

    private GameObject gazedObject = null;
    private bool cursorEnabled = false, isCursorTriggered = false, isCursorDealy = false;

    private float handMovementOffset = 1.0f, swipeCursorOffset = 0.75f, ballDetectOffset = 4.0f, displayDelay = 0.5f;
    // swipeCursorOffset (SwipeCursor Placement Offset from Target) / ballDetectOffset (Detection Threshold) / displayDelay (ITI between MOS activation)
    private int cursorArea = 3;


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
        
        if (cursorEnabled) swipeCursor.transform.LookAt(GameObject.FindGameObjectWithTag("MainCamera").transform);
    }


    private void TechniqueFrame()
    {
        if (pinchManager.isSemiPinchState(true))
        {
            GameObject isGazingObject = GetGazedObject();

            if (isGazingObject != null)
            {
                if (gazedObject != null && gazedObject != isGazingObject)
                {
                    isCursorDealy = false;
                    disableCursor();
                    enableCursor(isGazingObject);
                }
                else if (gazedObject == null && !cursorEnabled && !isCursorDealy)
                {
                    enableCursor(isGazingObject);
                }
            }
            else if (isGazingObject == null)
            {
                isCursorDealy = false;
                disableCursor();
            }

            // if cursor enabled, update movement!
            if (cursorEnabled)
            {
                updateCursorMovement();
                checkCursorBall();
            }

            // if cursor touches object, trigger method!
            if (cursorEnabled && isCursorTriggered)
            {
                //Debug.Log("Swipe Detected!");
                UpdateObjects(isGazingObject);
                StartCoroutine(DelayCursorDisplay(displayDelay, isGazingObject));
            }
        }
        // Full Release Pinch
        else if (pinchManager.isReleasePinchState(true))
        {
            isCursorDealy = false;
            disableCursor();

            // Unselect All
            unselectAllTargets();
        }
        // Pinch
        else
        {
            isCursorDealy = false;
            disableCursor();
        }
    }


    IEnumerator DelayCursorDisplay(float delay, GameObject isGazingObject)
    {
        disableCursor();
        isCursorDealy = true;

        yield return new WaitForSeconds(delay);

        if (isCursorDealy)
        {
            enableCursor(isGazingObject);
            isCursorDealy = false;
        }
    }


    private void updateCursorMovement()
    {
        Transform ball = swipeCursor.transform.GetChild(0);
        Vector3 handMovement;

        // Get Semi-Pinch Position
        Vector3 SemiPinchPos = GetPinchPosition();
        if (use1EuroFilter)
        {
            SemiPinchPos = oneEuroFilter.Filter(SemiPinchPos);
        }
        handMovement = SemiPinchPos - lastSemiPinchPos;

        //Vector Projection
        GameObject cam = GameObject.FindGameObjectWithTag("MainCamera");
        Vector3 gndNormVector = cam.transform.position - swipeCursor.transform.position;
        gndNormVector.Normalize();
        Vector3 projectedMovement = Vector3.ProjectOnPlane(handMovement, gndNormVector);

        //Move Ball
        Vector3 nextBallPos = ball.transform.position + (projectedMovement * handMovementOffset);
        if (ballInArea(swipeCursor, nextBallPos))  //Limit the Ball movement on the Cursor
            ball.transform.position = nextBallPos;

        lastSemiPinchPos = SemiPinchPos;
    }

    private bool ballInArea(GameObject area, Vector3 ballPos)
    {
        float radius = area.transform.localScale.x / cursorArea;  // Move Range Adjust
        float distance = Vector3.Distance(ballPos, area.transform.position);
        return distance <= radius;
    }

    private void checkCursorBall()
    {
        Transform ball = swipeCursor.transform.GetChild(0);
        Vector3 checkVal = ball.localPosition - new Vector3(0, 0, 0);

        if (!setCursorRight)
        {
            if (checkVal.x < -swipeCursor.transform.localScale.x * ballDetectOffset)
            {
                isCursorTriggered = true;
            }
        }
        else if (setCursorRight)
        {
            if (checkVal.x > swipeCursor.transform.localScale.x * ballDetectOffset)
            {
                isCursorTriggered = true;
            }
        }
    }


    private void disableCursor()
    {
        cursorEnabled = false;
        isCursorTriggered = false;
        gazedObject = null;
        swipeCursor.transform.position = new Vector3(0, 0, 0);
        Transform ball = swipeCursor.transform.GetChild(0);
        ball.transform.position = new Vector3(0, 0, 0);
        swipeCursor.SetActive(false);
    }

    private void enableCursor(GameObject curGazeObj)
    {
        cursorEnabled = true;
        isCursorTriggered = false;
        swipeCursor.SetActive(true);
        gazedObject = curGazeObj;
        lastSemiPinchPos = GetPinchPosition();

        GameObject targetPoint = new GameObject();
        targetPoint.transform.position = gazedObject.transform.position;
        swipeCursor.transform.parent = targetPoint.transform;
        targetPoint.transform.LookAt(GameObject.FindGameObjectWithTag("MainCamera").transform);

        float displayOffset = gazedObject.transform.localScale.x * swipeCursorOffset;
        if (setCursorRight)
            swipeCursor.transform.localPosition = new Vector3(0, 0, 0) - new Vector3(displayOffset, 0.0f, 0.0f);
        else
            swipeCursor.transform.localPosition = new Vector3(0, 0, 0) + new Vector3(displayOffset, 0.0f, 0.0f);

        swipeCursor.transform.LookAt(GameObject.FindGameObjectWithTag("MainCamera").transform);
        swipeCursor.transform.parent = null;
        Destroy(targetPoint);

        setCursorColor(curGazeObj);
    }

    protected virtual void setCursorColor(GameObject curGazeObj)
    {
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
