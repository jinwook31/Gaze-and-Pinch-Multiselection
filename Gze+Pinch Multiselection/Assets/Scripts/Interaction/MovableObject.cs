using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovableObject : MonoBehaviour
{
    // Dragging related values
    public enum ObjectMovingState { Released, Dragging };
    public ObjectMovingState objectMovingState = ObjectMovingState.Released;

    // Selection Status related values
    public enum ObjectSelectionState { Unselected, Gazed, Selected };
    public ObjectSelectionState objectSelectionState = ObjectSelectionState.Unselected;
    private ObjectSelectionState prevObjectSelectionState = ObjectSelectionState.Unselected;


    private enum ObjectColor { Default, Highlight, Hover, Correct, Wrong };
    private Outline outline;

    private ObjectColor objectColor = ObjectColor.Default;
    public Material defaultMaterial;
    public Material correctCubeMaterial;
    public Material wrongCubeMaterial;

    private bool isInArea = false;


    // Start is called before the first frame update
    void Start()
    {
        outline = GetComponent<Outline>();
        outline.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        // Gazed - yellow
        // Selected - green
        // Unselected - None
        // Dragging - Darker Green??

        if (isInArea)
        {
            Hovering(false);
            Highlight(true);
            return;
        }

        if (objectMovingState == ObjectMovingState.Dragging)
        {
            Hovering(false);
            Highlight(true);  // Maybe Darker Green in dragging state?
        }
        else if (objectSelectionState == ObjectSelectionState.Gazed)
        {
            Hovering(true);
            Highlight(false);

        }
        else if (objectSelectionState == ObjectSelectionState.Selected)
        {
            Hovering(false);
            Highlight(true);

        }
        else
        {
            Hovering(false);
            Highlight(false);
        }
    }



    public void Highlight(bool highlight)
    {
        if (highlight && objectColor == ObjectColor.Default)
        {
            objectColor = ObjectColor.Highlight;
            outline.enabled = true;
            outline.OutlineColor = Color.green;
        }
        else if (!highlight && objectColor == ObjectColor.Highlight)
        {
            objectColor = ObjectColor.Default;
            outline.enabled = false;
        }
    }


    public void Hovering(bool hovering)
    {
        if (hovering && objectColor == ObjectColor.Default)
        {
            objectColor = ObjectColor.Hover;
            outline.enabled = true;
            outline.OutlineColor = Color.yellow;
        }
        else if (!hovering && objectColor == ObjectColor.Hover)
        {
            objectColor = ObjectColor.Default;
            outline.enabled = false;
        }
    }


    public void SetCorrectMaterial()
    {
        ChangeMaterial(correctCubeMaterial);
        objectColor = ObjectColor.Correct;
    }

    public void SetWrongMaterial()
    {
        ChangeMaterial(wrongCubeMaterial);
        objectColor = ObjectColor.Wrong;
    }

    public void SetDefaultMaterial()
    {
        ChangeMaterial(defaultMaterial);
        objectColor = ObjectColor.Default;
    }

    private void ChangeMaterial(Material material)
    {
        GetComponent<Renderer>().material = material;
    }

    public void setIsInArea(bool status)
    {
        isInArea = status;
    }
}
