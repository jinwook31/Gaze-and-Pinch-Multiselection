using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class poseIndicator : MonoBehaviour{
    private Renderer _renderer;

    private int status = -1;
    private float transparent = 0.35f;

    // Start is called before the first frame update
    void Start(){
        _renderer = gameObject.GetComponent<Renderer>();
    }

    public void setStatus(int status){
        this.status = status;

        switch(status){
            case 0:  //pinch
                _renderer.material.color = new Color(0f, 1.0f, 0, transparent);
                break;

            case 1:  //half pinch
                _renderer.material.color = new Color(1.0f, 1.0f, 0, transparent);
                break;

            case 2:  //release pinch
                _renderer.material.color = new Color(1.0f, 0, 0, transparent);
                break;

            default:
                break;
        }
    }
}
