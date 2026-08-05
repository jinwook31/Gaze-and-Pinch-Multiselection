using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class MOSTechniqueBase : MonoBehaviour
{
    [Header("From Technique Base")]
    public int framesBeforeUnpinch;
    protected Vector3 handToFingerOffset = new Vector3(0.1f, 0.08f, 0.028f);
    protected bool pinchedLastFrame = false;
    public HandManager handManager;
    public PinchManager pinchManager;

    [Header("1€ Filter On Hands")]
    public bool use1EuroFilter;
    public float filterFreq;
    public float filterMinCutoff;
    public float filterBeta;
    public float filterDCutoff;
    protected OneEuroFilter<Vector3> oneEuroFilter;

    [Header("Gaze FilterBeta")]
    public float gazeFilterBeta;


    protected bool _active;
    public bool Active
    {
        get => _active;
        set
        {
            _active = value;
            this.gameObject.SetActive(value);
            this.enabled = value;
        }
    }

    public Vector3 GetPinchPosition()
    {
        // Set object depth to hand depth i.e. where hand would intersect at 90 degrees with gaze direction
        Transform handAnchor = handManager.GetMainHandAnchor();

        return handAnchor.gameObject.transform.position -
               handToFingerOffset.x * handAnchor.gameObject.transform.right -
               handToFingerOffset.y * handAnchor.gameObject.transform.up -
               handToFingerOffset.z * handAnchor.gameObject.transform.forward;
    }

    public Quaternion GetHandRotation()
    {
        Transform handAnchor = handManager.GetMainHandAnchor();

        return handAnchor.rotation;
    }


    public GameObject GetGazedObject()
    {
        RaycastHit hitInfo;
        bool didHit = Physics.Raycast(GlobalGazeInfo.GazeOrigin, GlobalGazeInfo.GazeDirection, out hitInfo, 10f, LayerMask.GetMask("GazeTarget"));

        if (didHit)
        {
            return hitInfo.collider.gameObject;
        }
        else
        {
            return null;
        }
    }
    
    
    /**
    public GameObject GetGazedObject()
    {
        GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag("MovableObject");

        foreach (GameObject obj in taggedObjects)
        {
            MovableObject objectStatus = obj.GetComponent<MovableObject>();

            if (objectStatus != null)
            {
                if (objectStatus.objectSelectionState == MovableObject.ObjectSelectionState.Gazed)
                {
                    return obj;
                }
            }
        }

        return null;
    }
    **/
}
