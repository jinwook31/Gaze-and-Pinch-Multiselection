using System;
using System.Collections;
using System.Collections.Generic;
using Palmmedia.ReportGenerator.Core.Parser.Filtering;
using UnityEngine;


public enum Technique{
    DirectPinch,  // Direct Pinch is not compatible with Multiselection
    GazeAndPinch
}


public class InteractionTechManager : MonoBehaviour
{
    public Handedness handedness;
    public enum Handedness { Left, Right }
    
    public EyeGaze eyeGaze;
    public GazeCursor gazeCursor;
    private float defaultFilterBeta;

    [Header("Techniques")]
    public Technique_DirectPinch directPinchTechnique;
    public Technique_GazeAndPinch gazeAndPinchTechnique;


    [Header("Options")]
    public Technique startupTechnique;
    private Technique _technique;
    public Technique CurrentTechnique
    {
        get => _technique;
        set
        {
            _technique = value;
            
            switch (value)
            {
                case Technique.DirectPinch:
                    EnableTechnique(directPinchTechnique);
                    break;
                    
                case Technique.GazeAndPinch:
                    EnableTechnique(gazeAndPinchTechnique);
                    break;
                    
                default:
                    throw new NotImplementedException();
            }
        }
    }

    public TechniqueBase CurrentTechniqueScript { get; private set; } = null;

    private void DisableAllTechniques()
    {
        directPinchTechnique.Active = false;
        gazeAndPinchTechnique.Active = false;
    }

    private void EnableTechnique(TechniqueBase technique)
    {
        DisableAllTechniques();
        technique.Active = true;
        CurrentTechniqueScript = technique;

        eyeGaze.filterBeta = defaultFilterBeta;
        gazeCursor.useGazeCursor = true;

        if (technique is Technique_DirectPinch)
        {
            gazeCursor.useGazeCursor = false;
        }
        else if(technique is Technique_GazeAndPinch)
        {
            
        }
    }

    private void Start()
    {
        defaultFilterBeta = eyeGaze.filterBeta;
        CurrentTechnique = startupTechnique;
    }

    private void Update()
    {
        bool techniqueChanged = true;
        if (Input.GetKeyDown(KeyCode.Alpha1)) 
        {
            CurrentTechnique = Technique.DirectPinch;
        }
        else if(Input.GetKeyDown(KeyCode.Alpha2))
        {
            CurrentTechnique = Technique.GazeAndPinch;
        }
        else
        {
            techniqueChanged = false;
        }
        

        if (techniqueChanged){
            Debug.Log("Technique Changed! Current Interaction is based on : " + CurrentTechnique);
        }

    }
}
