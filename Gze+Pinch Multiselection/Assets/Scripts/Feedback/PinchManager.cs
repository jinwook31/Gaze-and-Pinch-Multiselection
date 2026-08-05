using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PinchManager : MonoBehaviour
{
    [Header("References")]
    public poseIndicator leftStatusDisplay;
    public poseIndicator rightStatusDisplay;
    public HandManager handManager;
    public InteractionTechManager interactionManager;


    public enum PinchState { fullPinch, semiPinch, releasePinch, none };
    private PinchState mainPinchStatus = PinchState.none;
    private PinchState subPinchStatus = PinchState.none;


    [Header("Threshold")]
    public float fullPinchThreshold;
    public float releasePinchEnterThreshold;
    public float releasePinchExitThreshold;


    // Update is called once per frame
    void Update()
    {
        int pinchStatus;

        // Main Hand Pose Status
        mainPinchStatus = isPinchDetected(true);
        pinchStatus = (int)mainPinchStatus;
        if(interactionManager.handedness == InteractionTechManager.Handedness.Right)
            rightStatusDisplay.setStatus(pinchStatus);
        else
            leftStatusDisplay.setStatus(pinchStatus);


        // Sub Hand Pose Status
        subPinchStatus = isPinchDetected(false);
        pinchStatus = (int)subPinchStatus;
        if(interactionManager.handedness == InteractionTechManager.Handedness.Right)
            leftStatusDisplay.setStatus(pinchStatus);
        else
            rightStatusDisplay.setStatus(pinchStatus);
    }

    public bool isSemiPinchState(bool isMainHand){
        if(isMainHand){
            if(mainPinchStatus == PinchState.semiPinch){
                return true;
            }else{
                return false;
            }
        }else{
            if(subPinchStatus == PinchState.semiPinch){
                return true;
            }else{
                return false;
            }
        }
    }

    public bool isPinchState(bool isMainHand){
        if(isMainHand){
            if(mainPinchStatus == PinchState.fullPinch){
                return true;
            }else{
                return false;
            }
        }else{
            if(subPinchStatus == PinchState.fullPinch){
                return true;
            }else{
                return false;
            }
        }
    }

    public bool isReleasePinchState(bool isMainHand){
        if(isMainHand){
            if(mainPinchStatus == PinchState.releasePinch){
                return true;
            }else{
                return false;
            }
        }else{
            if(subPinchStatus == PinchState.releasePinch){
                return true;
            }else{
                return false;
            }
        }
    }


    private PinchState isPinchDetected(bool isMainHand){
        OVRHand hand;
        Transform indexTip, thumbTip;
        PinchState curPinchStatus;

        if(isMainHand){
            hand = handManager.GetOVRMainHand();
            indexTip = handManager.GetMainIndexTip();
            thumbTip = handManager.GetMainThumbTip();
            curPinchStatus = mainPinchStatus;
        }else{
            hand = handManager.GetOVRSubHand();
            indexTip = handManager.GetSubIndexTip();
            thumbTip = handManager.GetSubThumbTip();
            curPinchStatus = subPinchStatus;
        }

        bool isHighConfidence = hand.GetFingerConfidence(OVRHand.HandFinger.Index) == OVRHand.TrackingConfidence.High &&
                                hand.GetFingerConfidence(OVRHand.HandFinger.Thumb) == OVRHand.TrackingConfidence.High &&
                                hand.IsTracked;

        if(!isHighConfidence) return PinchState.none;


        float distance = Vector3.Distance(indexTip.position, thumbTip.position);

        // Pinch Status Classification Logic
        if(distance <= fullPinchThreshold){
            return PinchState.fullPinch;

        }else if(distance > fullPinchThreshold){
            if(distance >= releasePinchEnterThreshold){
                return PinchState.releasePinch;

            }else if(curPinchStatus == PinchState.releasePinch && distance <= releasePinchExitThreshold){
                return PinchState.semiPinch;

            }else{
                return PinchState.semiPinch;
            }
        }

        return PinchState.none;
    }
}
