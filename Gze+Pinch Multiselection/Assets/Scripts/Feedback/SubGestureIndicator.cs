using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SubGestureIndicator : MonoBehaviour
{
    
    private enum SubGestureType { None, Microgesture, Middle }

    [Header("References")]
    public HandManager handManager;
    private SubGestureType _currentState = SubGestureType.None;
    private bool isEnableCursor = false;

    private Renderer _renderer;
    private float transparent = 0.35f;
    private bool _previousIsEnableCursor = false;


    // Start is called before the first frame update
    void Start()
    {
        _renderer = gameObject.GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isEnableCursor != _previousIsEnableCursor)
        {
            _renderer.enabled = isEnableCursor;
            _previousIsEnableCursor = isEnableCursor;
        }

        if (isEnableCursor)
        {
            updateCursorLocation();
        }
    }

    private void updateCursorLocation()
    {
        if (_currentState == SubGestureType.Microgesture)
        {
            Transform thumbTip = handManager.GetMainThumbTip();
            gameObject.transform.position = thumbTip.position;
            
        }
        else if (_currentState == SubGestureType.Middle)
        {
            Transform middleTip = handManager.GetMainMiddleTip();
            gameObject.transform.position = middleTip.position;
        }
    }

    public void setSubGesture(string type)
    {
        if (type.Equals("Microgesture", StringComparison.OrdinalIgnoreCase))
        {
            _currentState = SubGestureType.Microgesture;
        }
        else if(type.Equals("Middle", StringComparison.OrdinalIgnoreCase))
        {
            _currentState = SubGestureType.Middle;
        }
    }

    public void updateCursorColor(bool isTriggered)
    {
        if (isTriggered)
            _renderer.material.color = new Color(0f, 1.0f, 0, transparent);
        else
            _renderer.material.color = new Color(1.0f, 1.0f, 0, transparent);
    }

    public void enableCursor()
    {
        isEnableCursor = true;
    }

    public void disableCursor()
    {
        isEnableCursor = false;
    }
}
