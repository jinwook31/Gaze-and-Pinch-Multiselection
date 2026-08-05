using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultiselectionGrouper : MonoBehaviour{
    private bool isMerged = false, isDragging = false;
    private List<GameObject> dragStateObjects = new List<GameObject>();
    
    private List<Vector3> originalPositions = new List<Vector3>();
    private List<Quaternion> originalRotations = new List<Quaternion>();

    // Update is called once per frame
    void Update()
    {
    }

    public void mergeDragObjects(bool isAssembleDrag)
    {
        if (isMerged) return;
        isMerged = true;

        // Filter Draggable State Objects
        GameObject[] taggedObjects = GameObject.FindGameObjectsWithTag("MovableObject");

        foreach (GameObject obj in taggedObjects)
        {
            MovableObject objectStatus = obj.GetComponent<MovableObject>();
            if (objectStatus != null && objectStatus.objectMovingState == MovableObject.ObjectMovingState.Dragging)
            {
                dragStateObjects.Add(obj);
            }
        }

        // Locate Grouper position (center of the objects)
        Vector3 grouperPoint;
        if (dragStateObjects.Count > 1)
        {
            grouperPoint = CalculateObjectsCenter();
        }
        else
        {
            grouperPoint = dragStateObjects[0].transform.position;
        }
        gameObject.transform.position = grouperPoint;

        // Make objects to grouper child
        foreach (GameObject objs in dragStateObjects)
        {
            if (objs != null)
                objs.transform.SetParent(this.transform);
        }

        if(isAssembleDrag){
            GatherObjects(gameObject.transform.position);
        }
    }

    public void releaseMergedObjects(bool isAssembleDrag){
        if(!isMerged) return;
        isMerged = false;

        if(isAssembleDrag){
            ReturnObjectsToOriginalPosition();   
        }

        // Remove objects from child
        foreach (GameObject objs in dragStateObjects)
        {
            if (objs != null)
                objs.transform.SetParent(null);
        }

        dragStateObjects.Clear();
        gameObject.transform.position = Vector3.zero;
    }


    public GameObject retreiveMergedGrouper(){
        if(isMerged){
            return gameObject;
        }else{
            return null;
        }
    }

    public bool getIsMergedState(){
        return isMerged;
    }

    public int mergedObjectCount(){
        if(isMerged)
            return dragStateObjects.Count;
        else
            return 0;
    }

    public Vector3 CalculateObjectsCenter(){
        if (dragStateObjects == null || dragStateObjects.Count == 0){
            return Vector3.zero; 
        }

        Vector3 centerSum = Vector3.zero;
        foreach (GameObject obj in dragStateObjects){
            centerSum += obj.transform.position;
        }

        return centerSum / dragStateObjects.Count;
    }


    public void GatherObjects(Vector3 targetPosition)
    {
        originalPositions.Clear();
        originalRotations.Clear();

        foreach (GameObject obj in dragStateObjects)
        {
            if (obj != null)
            {
                //Debug.Log(obj.transform.localPosition);
                originalPositions.Add(obj.transform.localPosition);
                originalRotations.Add(obj.transform.rotation);
                obj.transform.position = targetPosition;
            }
        }
    }

    public void ReturnObjectsToOriginalPosition()
    {
        if (originalPositions.Count == dragStateObjects.Count)
        {
            for (int i = 0; i < dragStateObjects.Count; i++)
            {
                if (dragStateObjects[i] != null)
                {
                    //Debug.Log(originalPositions[i]);
                    dragStateObjects[i].transform.localPosition = originalPositions[i];
                    dragStateObjects[i].transform.rotation = originalRotations[i];
                }
            }
            originalPositions.Clear();
            originalRotations.Clear();
        }
    }
}
