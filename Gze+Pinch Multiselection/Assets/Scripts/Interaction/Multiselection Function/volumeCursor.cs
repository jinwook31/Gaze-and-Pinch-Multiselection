using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Animations;

public class volumeCursor : MonoBehaviour
{
    private Collider[] insideZone;
    private bool isCursorActive = false;
    private GameObject firstAnchor;

    public LayerMask detectableLayers;
    public float thickness;
    private Transform targetPosition; 
    private Vector3 prevLerpPosition;
    public float moveSpeed;

    private void FixedUpdate()
    {
        if (isCursorActive)
        {
            detectBoxCollider();

            if (targetPosition != null)
            {
                Vector3 updatePosition = Vector3.Lerp(prevLerpPosition, targetPosition.position, moveSpeed * Time.deltaTime);
                //Debug.Log(updatePosition);
                updateCursorArea(updatePosition);

                prevLerpPosition = updatePosition;
            }
            else
            {
                setInitArea();
            }
        }
    }

    public Collider[] getSelectedGroup()
    {
        return insideZone;
    }

    public GameObject getFirstAnchor()
    {
        return firstAnchor;
    }

    private void setInitArea()
    {
        gameObject.transform.localScale = new Vector3(thickness, thickness, thickness);
        gameObject.transform.position = firstAnchor.transform.position;
        prevLerpPosition = firstAnchor.transform.position;
    }

    private void detectBoxCollider()
    {
        BoxCollider boxCollider = gameObject.GetComponent<BoxCollider>();

        Vector3 center = gameObject.transform.position + gameObject.transform.TransformDirection(boxCollider.center);
        Vector3 halfExtents = Vector3.Scale(boxCollider.size / 2, gameObject.transform.localScale);
        Quaternion orientation = gameObject.transform.rotation;

        insideZone = Physics.OverlapBox(center, halfExtents, orientation, detectableLayers);

        checkIsInArea(insideZone);
    }

    public void enableCursor(GameObject firstAnchor)
    {
        this.firstAnchor = firstAnchor;
        isCursorActive = true;
    }

    public void disableCursor()
    {
        firstAnchor = null;
        isCursorActive = false;
        targetPosition = null;

        GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag("MovableObject");

        foreach (GameObject obj in taggedObjects){
            MovableObject objectStatus = obj.GetComponent<MovableObject>();

            if (objectStatus != null){
                objectStatus.setIsInArea(false);
            }
        }
    }

    private void checkIsInArea(Collider[] touchedObjs)
    {
        // HashSet으로 빠른 탐색을 위해 변환
        HashSet<GameObject> insideObjects = new HashSet<GameObject>();
        GameObject[] targets = GameObject.FindGameObjectsWithTag("MovableObject");

        foreach (var col in touchedObjs)
        {
            insideObjects.Add(col.gameObject);
        }

        foreach (var obj in targets)
        {
            MovableObject objectStatus = obj.GetComponent<MovableObject>();

            if (insideObjects.Contains(obj))
            {
                objectStatus.setIsInArea(true);
            }
            else
            {
                objectStatus.setIsInArea(false);
            }
        }
    }


    public void updateCursor(GameObject tempAnchor)
    {
        if (firstAnchor == null)
        {
            targetPosition = null;
            return;
        }
        else if (firstAnchor == tempAnchor)
        {
            setInitArea();
            return;
        }
        else if (tempAnchor == null)
        {
            return;
        }

        targetPosition = tempAnchor.transform;
    }


    private void updateCursorArea(Vector3 tempAnchorPosition)
    {
        // Update position and size of the Volume Cursor
        Vector3 pos1 = firstAnchor.transform.position;
        //Vector3 pos2 = tempAnchor.transform.position;
        Vector3 pos2 = tempAnchorPosition;

        // Position
        Vector3 center = (pos1 + pos2) / 2f;
        gameObject.transform.position = center;

        // Size
        Vector3 direction = pos2 - pos1;
        float length = direction.magnitude;
        float absoluteYDifference = Mathf.Abs(pos1.y - pos2.y);

        // Rotation
        gameObject.transform.rotation = Quaternion.LookRotation(Vector3.forward, Vector3.up);
        gameObject.transform.rotation = Quaternion.LookRotation(direction.normalized);

        Vector3 eulerAngles = gameObject.transform.rotation.eulerAngles;
        eulerAngles.x = 0f;
        gameObject.transform.rotation = Quaternion.Euler(eulerAngles);

        // Size
        if (absoluteYDifference > 0.1f)
            gameObject.transform.localScale = new Vector3(thickness, absoluteYDifference, length);
        else
            gameObject.transform.localScale = new Vector3(thickness, length / 2, length);
    }


    /**
    public void updateCursor(GameObject tempAnchor)
    {
        if (firstAnchor == null)
        {
            return;
        }
        else if (firstAnchor == tempAnchor || tempAnchor == null)
        {
            gameObject.transform.localScale = new Vector3(thickness, thickness, thickness);
            gameObject.transform.position = firstAnchor.transform.position;
            return;
        }

        // Update position and size of the Volume Cursor
        Vector3 pos1 = firstAnchor.transform.position;
        Vector3 pos2 = tempAnchor.transform.position;

        // Position
        Vector3 center = (pos1 + pos2) / 2f;
        gameObject.transform.position = center;

        // Size
        Vector3 direction = pos2 - pos1;
        float length = direction.magnitude;
        float absoluteYDifference = Mathf.Abs(pos1.y - pos2.y);

        // Rotation
        gameObject.transform.rotation = Quaternion.LookRotation(Vector3.forward, Vector3.up);
        gameObject.transform.rotation = Quaternion.LookRotation(direction.normalized);

        Vector3 eulerAngles = gameObject.transform.rotation.eulerAngles;
        eulerAngles.x = 0f;
        gameObject.transform.rotation = Quaternion.Euler(eulerAngles);

        // Size
        if (absoluteYDifference > 0)
            gameObject.transform.localScale = new Vector3(thickness, absoluteYDifference, length);
        else
            gameObject.transform.localScale = new Vector3(thickness, length / 2, length);
    }
    **/
}
