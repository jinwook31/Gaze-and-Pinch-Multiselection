using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MOSTechniqueSemiTiltBase : MOSTechniqueBase
{
    [Header("References")]
    public GameObject tiltCursor;
    protected Quaternion initialHandRotation;
    protected Vector3 initialCursorOffset;
    public bool setCursorRight = true;

    private GameObject gazedObject = null;
    private bool cursorEnabled = false, isCursorTriggered = false, isCursorDealy = false;

    private float tiltCursorOffset = 0.75f,  displayDelay = 0.5f;

    // triggerAngle: 트리거를 발생시킬 목표 각도 (30도)
    public float triggerAngle; 
    // sensitivity: 손 회전에 따른 공의 민감도 (1.0이면 1:1 매칭)
    public float sensitivity;

    // 현재 계산된 회전 각도를 저장하여 트리거 체크에 사용
    private float currentAngleDiff = 0f;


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
        
        if (cursorEnabled && tiltCursor != null) 
        {
            tiltCursor.transform.LookAt(GameObject.FindGameObjectWithTag("MainCamera").transform);
        }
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
                checkCursorTrigger();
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
        if (gazedObject == null) return;

        // 1. 손의 회전값 계산
        Quaternion currentHandRot = GetHandRotation(); 
        
        // 2. 각도 차이 계산 (Z축 Roll)
        // angleDifference가 양수면 오른쪽, 음수면 왼쪽 기울임이라고 가정
        float angleDifference = CalculateAngleDifference(initialHandRotation, currentHandRot);

        // 각도가 0보다 작으면(왼쪽으로 기울이면) 0으로 고정하여 움직이지 않게 함
        if (angleDifference < 0)
        {
            angleDifference = 0f;
        }

        // 3. 민감도 적용
        currentAngleDiff = angleDifference * sensitivity;

        // 4. 회전 축 결정 (카메라 -> 오브젝트 방향)
        Vector3 camToObjDir = (gazedObject.transform.position - GameObject.FindGameObjectWithTag("MainCamera").transform.position).normalized;

        // 5. 초기 오프셋 벡터를 해당 축을 기준으로 회전
        // Quaternion.AngleAxis는 (각도, 축)으로 회전 쿼터니언을 만듭니다.
        // -currentAngleDiff를 쓸지 +를 쓸지는 손의 회전 방향과 일치하도록 조정하세요.
        // (일반적으로 Z축 Roll과 화면상 회전 방향을 맞추기 위해 부호 확인 필요)
        Quaternion orbitRotation = Quaternion.AngleAxis(-currentAngleDiff, camToObjDir);
        
        Vector3 rotatedOffset = orbitRotation * initialCursorOffset;

        // 6. 최종 위치 적용 (오브젝트 위치 + 회전된 오프셋)
        tiltCursor.transform.position = gazedObject.transform.position + rotatedOffset;
    }

    // 두 쿼터니언 사이의 Z축(Roll) 각도 차이를 계산하는 헬퍼 함수
    private float CalculateAngleDifference(Quaternion initial, Quaternion current)
    {
        // 초기 회전의 역을 현재 회전에 곱해 '변화량'만 추출
        Quaternion delta = Quaternion.Inverse(initial) * current;
        
        // Euler Angle로 변환 후 Z축 값을 가져옴 (일반적으로 손목 회전은 Z축 Roll)
        float angle = delta.eulerAngles.z;

        // 0~360도를 -180~180도로 변환 (왼쪽/오른쪽 구분을 위해)
        if (angle > 180) angle -= 360;

        // 손의 좌표계 특성에 따라 부호를 반전해야 할 수도 있습니다. 
        return -angle; 
    }

    private void checkCursorTrigger()
    {
        // setCursorRight가 true면 오른쪽으로 기울였을 때(각도가 양수일 때) 트리거
        if (setCursorRight)
        {
            if (currentAngleDiff >= triggerAngle)
            {
                isCursorTriggered = true;
            }
        }
        else
        {
            // 왼쪽 배치일 경우 왼쪽으로 기울였을 때(각도가 음수일 때) 트리거
            // 단, triggerAngle은 양수(30도)이므로 부호 처리 주의
            if (currentAngleDiff <= -triggerAngle)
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
        tiltCursor.transform.position = Vector3.zero;
        Transform ball = tiltCursor.transform.GetChild(0);
        ball.transform.position = Vector3.zero;
        tiltCursor.SetActive(false);
    }

    private void enableCursor(GameObject curGazeObj)
    {
        cursorEnabled = true;
        isCursorTriggered = false;
        tiltCursor.SetActive(true);
        gazedObject = curGazeObj;

        currentAngleDiff = 0f;
        initialHandRotation = GetHandRotation();

        // [변경] 초기 위치 계산 및 오프셋 벡터 저장
        Transform camTrans = GameObject.FindGameObjectWithTag("MainCamera").transform;
        
        // 1. 일단 타겟 위치로 이동
        tiltCursor.transform.position = gazedObject.transform.position;
        
        // 2. 카메라를 바라보게 함
        tiltCursor.transform.LookAt(camTrans);

        // 3. 거리 오프셋 계산 (오브젝트 크기 고려)
        float displayOffset = gazedObject.transform.localScale.x * tiltCursorOffset;

        // 4. 로컬 좌표계에서 좌/우 이동        
        Vector3 offsetDir;
        if (setCursorRight)
            offsetDir = camTrans.right; // 카메라 기준 오른쪽
        else
            offsetDir = -camTrans.right; // 카메라 기준 왼쪽

        // 최종 초기 위치 설정
        tiltCursor.transform.position = gazedObject.transform.position + (offsetDir * displayOffset);
        
        // 5. [중요] 타겟에서 커서까지의 초기 벡터를 저장해둡니다. (이 벡터를 나중에 회전시킴)
        initialCursorOffset = tiltCursor.transform.position - gazedObject.transform.position;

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

