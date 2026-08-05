using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    public InteractionTechManager interactionManager;
    public OVRHand rightOVRHand;
    public OVRHand leftOVRHand;
    public Transform leftHandAnchor;
    public Transform rightHandAnchor;
    public Transform leftThumbTip;
    public Transform rightThumbTip;
    public Transform leftMiddleTip;
    public Transform rightMiddleTip;
    public Transform leftThumbPad;
    public Transform rightThumbPad;
    public Transform leftIndexTip;
    public Transform rightIndexTip;
    public Transform leftIndexPad;
    public Transform rightIndexPad;
    // Pad is for OVRHands, Currently using OpenXR

    public Transform leftIndexDistal;
    public Transform rightIndexDistal;

    public Transform leftThumbProximal;
    public Transform rightThumbProximal;

    public GameObject leftMicroPalmRayPos, rightMicroPalmRayPos;
    public GameObject leftSemiPalmRayPos, rightSemiPalmRayPos;
    public GameObject leftMiddleTipRayPos, rightMiddleTipRayPos;


    public Transform GetMainHandAnchor()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? rightHandAnchor : leftHandAnchor;
    }

    public OVRHand GetOVRMainHand()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? rightOVRHand : leftOVRHand;
    }

    public OVRHand GetOVRSubHand()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? leftOVRHand : rightOVRHand;
    }

    public Transform GetMainThumbTip()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? rightThumbTip : leftThumbTip;
    }

    public Transform GetSubThumbTip()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? leftThumbTip : rightThumbTip;
    }


    public Transform GetMainThumbPad()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? rightThumbPad : leftThumbPad;
    }

    public Transform GetMainIndexTip()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? rightIndexTip : leftIndexTip;
    }

    public Transform GetSubIndexTip()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? leftIndexTip : rightIndexTip;
    }

    public Transform GetMainMiddleTip()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? rightMiddleTip : leftMiddleTip;
    }

    public Transform GetSubMiddleTip()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? leftMiddleTip : rightMiddleTip;
    }

    public Transform GetMainIndexPad()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? rightIndexPad : leftIndexPad;
    }

    public Transform GetMainIndexDistal()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? rightIndexDistal : leftIndexDistal;
    }

    public Transform GetSubIndexDistal()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? leftIndexDistal : rightIndexDistal;
    }

    public Transform GetMainThumbProximal()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? rightThumbProximal : leftThumbProximal;
    }

    public Transform GetSubThumbProximal()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? leftThumbProximal : rightThumbProximal;
    }


    public GameObject GetMainMicroPalmRayPos()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? rightMicroPalmRayPos : leftMicroPalmRayPos;
    }

    public GameObject GetSubMicroPalmRayPos()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? leftMicroPalmRayPos : rightMicroPalmRayPos;
    }

    public GameObject GetMainSemiPalmRayPos()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? rightSemiPalmRayPos : leftSemiPalmRayPos;
    }

    public GameObject GetSubSemiPalmRayPos()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? leftSemiPalmRayPos : rightSemiPalmRayPos;
    }

    public GameObject GetMainMiddleTipRayPos()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? rightMiddleTipRayPos : leftMiddleTipRayPos;
    }

    public GameObject GetSubMiddleTipRayPos()
    {
        return interactionManager.handedness == InteractionTechManager.Handedness.Right ? leftMiddleTipRayPos : rightMiddleTipRayPos;
    }
}
