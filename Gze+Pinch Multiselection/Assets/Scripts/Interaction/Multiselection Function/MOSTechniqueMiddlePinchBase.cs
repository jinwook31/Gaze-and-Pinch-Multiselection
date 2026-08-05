using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MOSTechniqueMiddlePinchBase : MOSTechniqueBase
{
    [Header("References")]
    protected Vector3 lastTapPos;
    protected bool isVolumeEnabled = false;


    private enum PinchState { None, FullReleasePinch, MiddlePinch, MiddleRelease }
    private PinchState _currentState = PinchState.None;
    private PinchState _previousState = PinchState.None;
    private PinchState _pendingState = PinchState.None;
    private GameObject _previousGazedObject = null;


    [Header("Status Threshold")]
    public SubGestureIndicator indicator;
    public float StateHoldDuration; //0.15f
    public float ungroupDuration; //0.3f
    public float middlePinchDistanceThreshold;  //0.02f
    private float _stateStartTime = 0f;

    [Header("Hand Visual Angle Area")]
    public bool isHandArea;


    protected virtual void UpdateObjects(GameObject target, bool isSemiPinch)
    {
    }

    protected virtual void SubclassStart()
    {
    }

    protected virtual void SubUpdate()
    {
    }

    protected virtual void interruptVolumeCursor()
    {
        _currentState = PinchState.None;
        _previousState = PinchState.FullReleasePinch;
        _pendingState = PinchState.None;
        _stateStartTime = 0f;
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
        //Perform Multiselection
        TechniqueFrame();
        SubUpdate();

        if (HasGazeObjectChanged())
        {
            _currentState = PinchState.None;
            _previousState = PinchState.None;
            _pendingState = PinchState.None;
            _stateStartTime = 0f;
        }
    }


    private void TechniqueFrame()
    {       
        // Determine the current detected state
        PinchState detectedState;
        if (isMiddlePinchState())
        {
            detectedState = PinchState.MiddlePinch;
        }
        else if (!isMiddlePinchState() && !pinchManager.isReleasePinchState(true))
        {
            detectedState = PinchState.MiddleRelease;
        }
        else if (!isMiddlePinchState() && pinchManager.isReleasePinchState(true))
        {
            detectedState = PinchState.FullReleasePinch;
        }
        else
        {
            detectedState = PinchState.None;
        }
        

        GameObject isGazingObject = GetGazedObject();
        if (isGazingObject != null)
        {
            gesturePending(detectedState);


            // Chage Final Status & Actions
            if (_currentState != _previousState)
            {
                switch (_currentState)
                {
                    case PinchState.MiddlePinch:
                        if (!isVolumeEnabled && isGazingObject != null)
                        {
                            interruptVolumeCursor();
                            UpdateObjects(isGazingObject, true);
                        }
                        break;

                    case PinchState.FullReleasePinch:
                        if (isVolumeEnabled)
                        {
                            interruptVolumeCursor();
                        }
                        else
                        {
                            interruptVolumeCursor();
                            unselectAllTargets();
                        }
                        break;

                    case PinchState.MiddleRelease:
                        if (isVolumeEnabled && isGazingObject != null || isHandArea&& isVolumeEnabled)
                            UpdateObjects(isGazingObject, false);
                        break;
                }
            }

            _previousState = _currentState;

        }
        else    // If not gazing object, Only activate Full Release Pinch related functions
        {
            gesturePending(detectedState);

            // Chage Final Status & Actions
            if (_currentState != _previousState)
            {
                switch (_currentState)
                {
                    case PinchState.MiddlePinch:
                        break;

                    case PinchState.FullReleasePinch:
                        if (isVolumeEnabled)
                        {
                            interruptVolumeCursor();
                        }
                        else
                        {
                            interruptVolumeCursor();
                            unselectAllTargets();
                        }
                        break;

                    case PinchState.MiddleRelease:
                        if (isHandArea && isVolumeEnabled)
                            UpdateObjects(isGazingObject, false);

                        if (!isHandArea && isVolumeEnabled)
                            interruptVolumeCursor();
                        break;
                }
            }

            _previousState = _currentState;
        }
    }

    private bool isMiddlePinchState()
    {
        Transform middleTip = handManager.GetMainMiddleTip();
        Transform thumbTip = handManager.GetMainThumbTip();

        float distance = Vector3.Distance(middleTip.position, thumbTip.position);

        if (distance <= middlePinchDistanceThreshold)
        {
            indicator.updateCursorColor(true);
            return true;    //Middle Pinch
        }
        else
        {
            indicator.updateCursorColor(false);
            return false;   //Middle Pinch Released
        }
    }


    private void gesturePending(PinchState detectedState)
    {
        if (detectedState != _pendingState)
        {
            _pendingState = detectedState;
            _stateStartTime = Time.time;
        }

        if (!isVolumeEnabled && _pendingState == PinchState.FullReleasePinch)
        {
            if (_currentState != _pendingState && Time.time - _stateStartTime >= ungroupDuration)
            {
                _currentState = _pendingState;
            }

        }
        else
        {
            if (_currentState != _pendingState && Time.time - _stateStartTime >= StateHoldDuration)
            {
                _currentState = _pendingState;
            }
        }
    }

    private bool HasGazeObjectChanged()
    {
        GameObject currentGazedObject = GetGazedObject();

        if (currentGazedObject != _previousGazedObject)
        {
            _previousGazedObject = currentGazedObject;
            return true;
        }

        return false;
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
