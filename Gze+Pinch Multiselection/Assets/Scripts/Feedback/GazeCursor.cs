using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using System.Linq;
using UnityEngine;

public class GazeCursor : MonoBehaviour
{
    [Header("Gaze Settings")]
    public bool useGazeCursor;
    private bool _useGazeCursor;
    
    [SerializeField]
    private LayerMask layersToInclude;


    [Header("References")]
    public GameObject gazeCursorIcon;


    // Start is called before the first frame update
    void Start()
    {
        _useGazeCursor = useGazeCursor;
        gazeCursorIcon.SetActive(useGazeCursor);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (useGazeCursor != _useGazeCursor){
            _useGazeCursor = useGazeCursor;
            gazeCursorIcon.SetActive(useGazeCursor);
        }

        if (useGazeCursor){
            MoveGazeCursor();
        }
    }


    public void MoveGazeCursor()
    {
        var hits = Physics.RaycastAll(GlobalGazeInfo.GazeOrigin, GlobalGazeInfo.GazeDirection, 10f, layersToInclude);
        var sortedHits = hits.OrderBy(h => h.distance).ToArray();
        if (sortedHits.Length > 0)
        {
            gazeCursorIcon.transform.position = sortedHits[0].point;
            gazeCursorIcon.GetComponent<MeshRenderer>().enabled = false;
        }
        else
        {
            gazeCursorIcon.transform.position = GlobalGazeInfo.GazeOrigin + GlobalGazeInfo.GazeDirection * 3;
            gazeCursorIcon.GetComponent<MeshRenderer>().enabled = true;
        }

        gazeCursorIcon.transform.rotation = Quaternion.LookRotation(gazeCursorIcon.transform.position - GlobalGazeInfo.GazeOrigin, Vector3.up);
    }
}
