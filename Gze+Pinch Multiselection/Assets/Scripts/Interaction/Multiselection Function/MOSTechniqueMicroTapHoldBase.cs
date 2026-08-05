using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MOSTechniqueMicroTapHoldBase : MOSTechniqueBase
{
    [Header("References")]
    protected Vector3 lastTapPos;
    protected bool isVolumeEnabled = false;


    [Header("Microgesture Threshold")]
    public SubGestureIndicator indicator;
    public float tapThreshold;  // = 0.025f
    public float releaseThreshold;
    public float releasePinchTimeThreshold;


    // Define an enum to represent the different pinch states
    private enum MicroTapStatus { None, TapHold, TapRelease, SemiPinch, FullReleasePinch }
    private MicroTapStatus _currentState = MicroTapStatus.None;
    private MicroTapStatus _previousState = MicroTapStatus.None;
    private MicroTapStatus _pendingState = MicroTapStatus.None;


    //private enum PinchState { None, SemiPinch, Pinch, FullReleasePinch }


    [Header("Status Threshold")]
    public float StateHoldDuration; //0.15f
    public float ungroupDuration; //0.3f
    private float _stateStartTime = 0f;
    private GameObject _previousGazedObject = null;

    [Header("Hand Visual Angle Area")]
    public bool isHandArea;


    protected virtual void UpdateObjects(GameObject target, bool isTapHold)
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
        _currentState = MicroTapStatus.None;
        _previousState = MicroTapStatus.SemiPinch;
        _pendingState = MicroTapStatus.None;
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
        TechniqueFrame();
        SubUpdate();

        if (HasGazeObjectChanged())
        {
            _currentState = MicroTapStatus.None;
            _previousState = MicroTapStatus.None;
            _pendingState = MicroTapStatus.None;
            _stateStartTime = 0f;
        }
    }


    private bool detectMicroTapEvent()
    {
        Transform indexPip = handManager.GetMainIndexDistal();
        Transform thumbTip = handManager.GetMainThumbTip();

        float distance = Vector3.Distance(indexPip.position, thumbTip.position);
        //Debug.Log("Distance : " + distance);

        // Rotation에 따라서 threshold 다르게 가져가기!! @@@

        if (_currentState == MicroTapStatus.TapHold)   // Release 였다가 Hold 일 때
        {
            if (distance > releaseThreshold)
            {
                indicator.updateCursorColor(false);
                return false;  //Release
            }
            else
            {
                indicator.updateCursorColor(true);
                return true;   //Holding
            }
        }
        else
        {
            if (distance <= tapThreshold)
            {
                indicator.updateCursorColor(true);
                return true;  //Hold
            }
            else
            {
                indicator.updateCursorColor(false);
                return false;  //Not Tap Yet
            }
        }
    }

    private bool isMicroGesturePose()
    {
        Transform indexTip = handManager.GetMainIndexTip();
        Transform thumbProx = handManager.GetMainThumbProximal();

        //index와 thumb 사이의 각도를 기준으로 or indexTip - thumbProx 사이 거리로
        float distance = Vector3.Distance(indexTip.position, thumbProx.position);
        //Debug.Log("Distance : " + distance);

        if (distance <= 0.045f)
        {
            indicator.setSubGesture("Microgesture");
            indicator.enableCursor();
            return true;    //Micro
        }
        else
        {
            indicator.disableCursor();
            return false;   //None
        }
    }


    private void TechniqueFrame()
    {
        // Determine the current detected state
        MicroTapStatus detectedState;
        bool isMicroGesture = isMicroGesturePose();
        bool isTapHold = detectMicroTapEvent();

        if (isMicroGesture && isTapHold)
        {
            detectedState = MicroTapStatus.TapHold;
        }
        else if (!isMicroGesture && pinchManager.isSemiPinchState(true))
        {
            detectedState = MicroTapStatus.SemiPinch;
        }
        else if (!isMicroGesture && pinchManager.isReleasePinchState(true))
        {
            detectedState = MicroTapStatus.FullReleasePinch;
        }
        else if (isMicroGesture && !isTapHold)
        {
            detectedState = MicroTapStatus.TapRelease;
        }
        else
        {
            detectedState = MicroTapStatus.None;
        }


        GameObject isGazingObject = GetGazedObject();
        if (isGazingObject != null)
        {
            // if Volme Cursor is enabled, pinch is directly activated (Discremetat with Normal Pinch!)
            if (isVolumeEnabled && detectedState == MicroTapStatus.TapRelease)
            {
                _currentState = detectedState;
            }
            else    // Update _currentState only if the state has been maintained for a certain amount of time
            {
                // Update _currentState only if the state has been maintained for a certain amount of time
                gesturePending(detectedState);
            }


            // Chage Final Status & Actions
            if (_currentState != _previousState)
            {
                switch (_currentState)
                {
                    case MicroTapStatus.TapHold:
                        if (isGazingObject != null)
                            UpdateObjects(isGazingObject, true);
                        break;

                    case MicroTapStatus.SemiPinch:
                        if (isVolumeEnabled)
                            interruptVolumeCursor();
                        break;

                    case MicroTapStatus.FullReleasePinch:
                        unselectAllTargets();
                        break;

                    case MicroTapStatus.TapRelease:
                        if (isGazingObject != null&& isVolumeEnabled || isHandArea&& isVolumeEnabled)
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
                    case MicroTapStatus.TapHold:
                        break;

                    case MicroTapStatus.SemiPinch:
                        if (isVolumeEnabled)
                            interruptVolumeCursor();
                        break;

                    case MicroTapStatus.FullReleasePinch:
                        unselectAllTargets();
                        break;

                    case MicroTapStatus.TapRelease:
                        if (isHandArea&& isVolumeEnabled)
                            UpdateObjects(isGazingObject, false);

                        if (!isHandArea && isVolumeEnabled)
                            interruptVolumeCursor();
                            
                        break;
                }
            }

            _previousState = _currentState;
        }
    }


    private void gesturePending(MicroTapStatus detectedState)
    {
        if (detectedState != _pendingState)
        {
            _pendingState = detectedState;
            _stateStartTime = Time.time;
        }

        if (!isVolumeEnabled && _pendingState == MicroTapStatus.FullReleasePinch)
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