using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MicroGestureManager : MonoBehaviour
{
    [Header("References")]
    public HandManager handManager;
    public InteractionTechManager interactionManager;

    private MicroGesetureState mainMGStatus = MicroGesetureState.none;
    private MicroGesetureState subMGStatus = MicroGesetureState.none;

    private MicroGesetureState targetGesture = MicroGesetureState.none;


    // Update is called once per frame
    void Update()
    {
        // Main Hand Pose Status
        mainMGStatus = detectMicroGesture(true);

        // Sub Hand Pose Status
        subMGStatus = detectMicroGesture(false);
    }


    public bool getMicroGestureEvent(bool isMainHand, MicroGesetureState gesture)
    {
        if (isMainHand)
        {
            if (mainMGStatus == gesture)
            {
                mainMGStatus = MicroGesetureState.none;
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            if (subMGStatus == gesture)
            {
                subMGStatus = MicroGesetureState.none;
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    public void setTargetGesture(MicroGesetureState targetGesture)
    {
        this.targetGesture = targetGesture;
    }

    public MicroGesetureState getTargetGesture()
    {
        return targetGesture;
    }


    private MicroGesetureState detectMicroGesture(bool isMainHand)
    {
        OVRHand hand;
        MicroGesetureState curPinchStatus;

        if (isMainHand)
        {
            hand = handManager.GetOVRMainHand();
            curPinchStatus = mainMGStatus;
        }
        else
        {
            hand = handManager.GetOVRSubHand();
            curPinchStatus = subMGStatus;
        }

        // Wait until Interaction Manager receives event
        if (curPinchStatus != MicroGesetureState.none) return curPinchStatus;

        // Get Microgesture Event
        OVRHand.MicrogestureType microgesture = hand.GetMicrogestureType();
        MicroGesetureState receivedGesture = MicroGesetureState.none;
        switch (microgesture)
        {
            case OVRHand.MicrogestureType.NoGesture:
                break;

            case OVRHand.MicrogestureType.ThumbTap:
                Debug.Log("tap");
                receivedGesture = MicroGesetureState.tap;
                break;

            case OVRHand.MicrogestureType.SwipeLeft:
                Debug.Log("swipeLeft");
                receivedGesture = MicroGesetureState.swipeLeft;
                break;

            case OVRHand.MicrogestureType.SwipeRight:
                //Debug.Log("swipeRight");
                receivedGesture = MicroGesetureState.swipeRight;
                break;

            case OVRHand.MicrogestureType.SwipeForward:
                //Debug.Log("swipeForward");
                receivedGesture = MicroGesetureState.swipeForward;
                break;

            case OVRHand.MicrogestureType.SwipeBackward:
                //Debug.Log("swipeBackward");
                receivedGesture = MicroGesetureState.swipeBackward;
                break;

            case OVRHand.MicrogestureType.Invalid:
                break;

            default:
                break;
        }

        // Receive Only Target Gesture
        if (receivedGesture == targetGesture)
            return receivedGesture;
        else
            return MicroGesetureState.none;
    }
}
