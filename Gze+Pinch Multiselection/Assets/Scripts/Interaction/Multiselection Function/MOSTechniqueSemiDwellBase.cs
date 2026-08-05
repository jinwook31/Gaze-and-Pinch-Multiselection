using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MOSTechniqueSemiDwellBase : MOSTechniqueBase
{
    [Header("References")]
    public float dwellTimeThreshold; //500ms

    protected float gazedTimer = 0f;

    private GameObject gazedObject = null;
    private bool isGazingStarted = false;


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
    }


    private void TechniqueFrame()
    {
        if (pinchManager.isSemiPinchState(true))
        {
            GameObject isGazingObject = GetGazedObject();

            if (isGazingObject != null)
            {
                // 기존에 바라보던 Object와 다른 Object를 바라볼 때
                if (gazedObject != null && gazedObject != isGazingObject)
                {
                    setDwellTimer(isGazingObject);
                }
                // 기존 Gaze Object가 없을 때
                else if (gazedObject == null)
                {
                    setDwellTimer(isGazingObject);
                }

                if (isGazingStarted && gazedObject == isGazingObject)
                {
                    Debug.Log("Gazing Timer: " + gazedTimer);
                    gazedTimer += Time.deltaTime;
                }
            }
            else if (isGazingObject == null)
            {
                // gazed timer reset
                resetDwellTimer();
            }

            // if cursor enabled, update movement!
            if (isGazingStarted && gazedTimer >= dwellTimeThreshold)
            {
                UpdateObjects(isGazingObject);
                isGazingStarted = false; 
                gazedTimer = 0f;
            }
        }

        // Full Release Pinch
        else if (pinchManager.isReleasePinchState(true))
        {
            // Unselect All
            unselectAllTargets();
            resetDwellTimer();
        }

        // Pinch
        else
        {
            resetDwellTimer();
        }
    }

    private void setDwellTimer(GameObject isGazingObject)
    {
        // 새로운 타겟 설정 시 타이머 0으로 초기화
        gazedTimer = 0f;
        gazedObject = isGazingObject;
        isGazingStarted = true;
    }

    private void resetDwellTimer()
    {
        isGazingStarted = false;
        gazedObject = null; // 바라보던 객체 정보도 초기화
        gazedTimer = 0f;    // 타이머 초기화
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

