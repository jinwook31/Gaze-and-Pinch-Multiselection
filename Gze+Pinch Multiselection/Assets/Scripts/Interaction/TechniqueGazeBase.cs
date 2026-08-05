using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class TechniqueGazeBase : TechniqueBase
{
    [Header("References")]
    public PinchManager pinchManager;
    protected Vector3 lastPinchPos;
    protected bool overrideDontHighlight = false;
    public float pinchDelay;  //0.2f
    private int unpinchFrameCount = 0;

    private float pinchStartTime = 0f;
    private bool wasPinching = false;


    protected virtual void UpdateObjects()
    {
    }

    protected virtual void StartPinch()
    {
    }

    protected virtual void EndPinch()
    {
    }

    protected virtual void SubclassStart()
    {
    }


    // Start is called before the first frame update
    void Start()
    {
        SubclassStart();
    }

    // Update is called once per frame
    void Update()
    {
        TechniqueFrame();
    }


    private void TechniqueFrame()
    {
        // If pinch is detected, start dragging
        OVRHand pinchHand = handManager.GetOVRMainHand();
        bool isHighConfidence = pinchHand.GetFingerConfidence(OVRHand.HandFinger.Index) == OVRHand.TrackingConfidence.High &&
                                pinchHand.GetFingerConfidence(OVRHand.HandFinger.Thumb) == OVRHand.TrackingConfidence.High &&
                                pinchHand.IsTracked;
                                
        //bool isPinching = pinchHand.GetFingerIsPinching(OVRHand.HandFinger.Index);
        //bool isPinching = pinchManager.isPinchState(true);
        bool isPinching = IsStablePinching();

        // When Gaze is touched
        if (gazeHitTargetObject() || checkIsObjectDragging())
        {
            if (!isHighConfidence)   // Don't do anything if confidence is not high
                return;

            if (isPinching)
            {
                //First Pinch Enter
                if (checkObjectReleased() && !pinchedLastFrame)
                {
                    setDraggingObject();
                    StartPinch();
                }

                //After First Pinch, Start Dragging
                if (checkIsObjectDragging())
                {
                    unpinchFrameCount = 0;
                    UpdateObjects();
                }

                // Pinch Release & was dragging
            }
            else if (checkIsObjectDragging())
            {
                unpinchFrameCount++;

                if (unpinchFrameCount > framesBeforeUnpinch)
                {
                    EndPinch();
                    unpinchFrameCount = 0;
                    setReleaseObjects();
                }
            }
        }
        
        if (isHighConfidence)
            pinchedLastFrame = isPinching;
    }


    private bool gazeHitTargetObject()
    {
        RaycastHit hitInfo;
        bool didHit = Physics.Raycast(GlobalGazeInfo.GazeOrigin, GlobalGazeInfo.GazeDirection, out hitInfo, 10f, LayerMask.GetMask("GazeTarget"));
        
        if (didHit)
        {
            disableGazedStatus();

            MovableObject objectStatus = hitInfo.collider.gameObject.GetComponent<MovableObject>();
            if (objectStatus.objectSelectionState != MovableObject.ObjectSelectionState.Selected)
                objectStatus.objectSelectionState = MovableObject.ObjectSelectionState.Gazed;
            return true;

        }
        else
        {
            disableGazedStatus();
            return false;
        }
    }

    private void OnEnable()
    {
        setObjStateInit();
    }

    private void OnDisable()
    {
        setObjStateInit();
    }

    private bool IsStablePinching()
    {
        bool isPinching = pinchManager.isPinchState(true);

        if (isPinching)
        {
            if (!wasPinching)
            {
                // 새롭게 pinch 시작
                pinchStartTime = Time.time;
                wasPinching = true;
            }

            // pinch 상태가 100ms 이상 유지된 경우
            if (Time.time - pinchStartTime >= pinchDelay)
            {
                return true;
            }
        }
        else
        {
            // pinch가 해제되면 초기화
            wasPinching = false;
            pinchStartTime = 0f;
        }

        return false;
    }


    /// <summary>
    /// Below Functions are for Checking Multiple Movable Object Status
    /// Not Required for single target, but for multiple target context & Multiselection
    /// Also works for single target case too!
    /// </summary>
    private bool checkObjectReleased()
    {
        GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag("MovableObject");

        foreach (GameObject obj in taggedObjects)
        {
            MovableObject objectStatus = obj.GetComponent<MovableObject>();

            if (objectStatus != null)
            {
                if (objectStatus.objectSelectionState == MovableObject.ObjectSelectionState.Gazed || objectStatus.objectSelectionState == MovableObject.ObjectSelectionState.Selected)
                {
                    if (objectStatus.objectMovingState != MovableObject.ObjectMovingState.Released)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    private void setDraggingObject(){
        GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag("MovableObject");

        foreach (GameObject obj in taggedObjects){
            MovableObject objectStatus = obj.GetComponent<MovableObject>();

            if (objectStatus != null){
                if(objectStatus.objectSelectionState == MovableObject.ObjectSelectionState.Gazed || objectStatus.objectSelectionState == MovableObject.ObjectSelectionState.Selected){
                    objectStatus.objectMovingState = MovableObject.ObjectMovingState.Dragging;
                }
            }
        }
    }

    private void setReleaseObjects(){
        GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag("MovableObject");

        foreach (GameObject obj in taggedObjects){
            MovableObject objectStatus = obj.GetComponent<MovableObject>();

            if (objectStatus != null && objectStatus.objectMovingState == MovableObject.ObjectMovingState.Dragging){
                objectStatus.objectMovingState = MovableObject.ObjectMovingState.Released;
            }
        }
    }

    private void disableGazedStatus(){
        // Disable Other Gazed Object (Except for Seleted Objects)
        GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag("MovableObject");

        foreach (GameObject obj in taggedObjects){
            MovableObject objectStatus = obj.GetComponent<MovableObject>();

            if (objectStatus != null && objectStatus.objectSelectionState != MovableObject.ObjectSelectionState.Selected){
                objectStatus.objectSelectionState = MovableObject.ObjectSelectionState.Unselected;
            }
        }
    }

    private bool checkIsObjectDragging(){
        GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag("MovableObject");

        foreach (GameObject obj in taggedObjects){
            MovableObject objectStatus = obj.GetComponent<MovableObject>();

            if (objectStatus != null && objectStatus.objectMovingState == MovableObject.ObjectMovingState.Dragging){
                return true;
            }
        }

        return false;
    }



    private void setObjStateInit(){
        GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag("MovableObject");

        foreach (GameObject obj in taggedObjects){
            MovableObject objectStatus = obj.GetComponent<MovableObject>();

            if (objectStatus != null){
                objectStatus.objectMovingState = MovableObject.ObjectMovingState.Released;
                objectStatus.objectSelectionState = MovableObject.ObjectSelectionState.Unselected;
            }
        }
    }
}
