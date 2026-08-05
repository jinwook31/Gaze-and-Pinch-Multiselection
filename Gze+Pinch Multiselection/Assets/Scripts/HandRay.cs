using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandRay : MonoBehaviour
{
    public float raycastDistance; 
    public LineRenderer lineRenderer;  
    private Ray ray;
    private GameObject origin;

    private Vector3 smoothedPosition;
    private Vector3 smoothedForward;
    public float smoothSpeed = 10f;

    void Start()
    {
        // Line Renderer 컴포넌트가 설정되지 않은 경우
        if (lineRenderer == null)
        {
            Debug.LogError("There is no Line Renderer.");
            return;
        }

        // Line Renderer Init
        lineRenderer.positionCount = 2;
        lineRenderer.SetWidth(0.0f, 0.0f);
        setRayColor(Color.green);

        smoothedPosition = transform.position;
        smoothedForward = transform.forward;
    }

    void Update()
    {
        // 위치와 방향을 Lerp로 보정
        smoothedPosition = Vector3.Lerp(smoothedPosition, transform.position, Time.deltaTime * smoothSpeed);
        smoothedForward = Vector3.Lerp(smoothedForward, transform.forward, Time.deltaTime * smoothSpeed);
        
        ray = new Ray(smoothedPosition, smoothedForward);

        lineRenderer.SetPosition(0, smoothedPosition);

        GameObject touchObj = getHandRayObject();

        if (touchObj == null)
        {
            lineRenderer.SetPosition(1, smoothedPosition + smoothedForward * raycastDistance);
        }
        else
        {
            float distance = Vector3.Distance(smoothedPosition, touchObj.transform.position);
            lineRenderer.SetPosition(1, smoothedPosition + smoothedForward * (distance + 0.1f));
        }
    }

    public GameObject getHandRayObject()
    {
        RaycastHit hitInfo;
        Ray smoothedRay = new Ray(smoothedPosition, smoothedForward);

        bool didHit = Physics.Raycast(smoothedRay, out hitInfo, raycastDistance, LayerMask.GetMask("GazeTarget"));

        if (didHit)
        {
            return hitInfo.collider.gameObject;
        }
        else
        {
            return null;
        }
    }

    public void setRayColor(Color color)
    {
        lineRenderer.material.color = color;
    }

    public void setRayOriginPosition(GameObject origin)
    {
        if (this.origin == origin) return;

        this.origin = origin;

        // gameObject를 origin의 child로 넣고, gameObject의 local position, rotation을 다 0으로 만들기
        gameObject.transform.SetParent(origin.transform);
        gameObject.transform.localPosition = Vector3.zero;
        gameObject.transform.localRotation = Quaternion.identity;
    }

    public void activateHandRay()
    {
        lineRenderer.SetWidth(0.001f, 0.001f);
    }

    public void deactivateHandRay()
    {
        lineRenderer.SetWidth(0.0f, 0.0f);
    }
}


/**
public class HandRay : MonoBehaviour
{
    public float raycastDistance; 
    public LineRenderer lineRenderer;  
    private Ray ray;
    private GameObject origin;

    void Start()
    {
        // Line Renderer 컴포넌트가 설정되지 않은 경우
        if (lineRenderer == null)
        {
            Debug.LogError("There is no Line Renderer.");
            return;
        }

        // Line Renderer Init
        lineRenderer.positionCount = 2;
        lineRenderer.SetWidth(0.0f, 0.0f);
        setRayColor(Color.green);
    }

    void Update()
    {
        ray = new Ray(gameObject.transform.position, gameObject.transform.forward);

        lineRenderer.SetPosition(0, gameObject.transform.position);
        GameObject touchObj = getHandRayObject();
        if (touchObj == null)
        {
            lineRenderer.SetPosition(1, gameObject.transform.position + ray.direction * raycastDistance);
        }
        else
        {
            float distance = Vector3.Distance(gameObject.transform.position, touchObj.transform.position);
            lineRenderer.SetPosition(1, gameObject.transform.position + ray.direction * (distance + 0.1f));
        }
    }

    public GameObject getHandRayObject(){
        RaycastHit hitInfo;
        ray = new Ray(gameObject.transform.position, gameObject.transform.forward);
        bool didHit = Physics.Raycast(ray, out hitInfo, raycastDistance, LayerMask.GetMask("GazeTarget"));

        if (didHit)
        {
            return hitInfo.collider.gameObject;
        }
        else
        {
            return null;
        }
    }

    public void setRayColor(Color color)
    {
        lineRenderer.material.color = color;
    }

    public void setRayOriginPosition(GameObject origin)
    {
        if (this.origin == origin) return;

        this.origin = origin;

        // gameObject를 origin의 child로 넣고, gameObject의 local position, rotation을 다 0으로 만들기
        gameObject.transform.SetParent(origin.transform);
        gameObject.transform.localPosition = Vector3.zero;
        gameObject.transform.localRotation = Quaternion.identity;
    }

    public void activateHandRay()
    {
        lineRenderer.SetWidth(0.001f, 0.001f);
    }

    public void deactivateHandRay()
    {
        lineRenderer.SetWidth(0.0f, 0.0f);
    }
}

**/