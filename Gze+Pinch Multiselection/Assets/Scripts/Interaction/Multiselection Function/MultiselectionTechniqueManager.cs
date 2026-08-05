using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum multiselectionTechnique
{
    None,

    //Serial
    semiSwipe,
    semiTilt,
    semiNDH,
    semiDwell,
    
    //Parallel (Persistent)
    microParallel,
    semiSwipeParallel,

    // Parallel (Quasi)
    microTapHoldParallel,
    pinchParallel,
    middlePinchParallel
}


public class MultiselectionTechniqueManager : MonoBehaviour
{
    [Header("Reference")]
    public InteractionTechManager interactionManager;
    public SubGestureIndicator subGestureIndicator;

    
    [Header("Serial Techniques")]
    public MOS_semiSwipe semiSwipeTechnique;
    public MOS_semiTilt semiTiltTechnique;
    public MOS_semiDwell semiDwellTechnique;
    public MOS_semiNDH semiNDHTechnique;

    
    [Header("Parallel Techniques")]
    public MOS_semiSwipeParallel semiSwipeParallelTechnique;
    public MOS_microGestureParallel microGesetureParallelTechnique;
    public MOS_microTapHoldParallel microTapHoldParallelTechnique;
    public MOS_semiPinchParallel semiPinchParallelTechnique;
    public MOS_middlePinchParallel middlePinchParallelTechnique;


    [Header("Options")]
    public multiselectionTechnique startupTechnique;
    private multiselectionTechnique _technique;
    public multiselectionTechnique CurrentTechnique
    {
        get => _technique;
        set
        {
            _technique = value;
            
            switch (value)
            {
                case multiselectionTechnique.None:
                    DisableAllTechniques();
                    break;
                    
                case multiselectionTechnique.semiSwipe:
                    EnableTechnique(semiSwipeTechnique);
                    break;

                case multiselectionTechnique.semiDwell:
                    EnableTechnique(semiDwellTechnique);
                    break;

                case multiselectionTechnique.semiTilt:
                    EnableTechnique(semiTiltTechnique);
                    break;

                case multiselectionTechnique.semiNDH:
                    EnableTechnique(semiNDHTechnique);
                    break;

                case multiselectionTechnique.semiSwipeParallel:
                    EnableTechnique(semiSwipeParallelTechnique);
                    break;

                case multiselectionTechnique.microParallel:
                    EnableTechnique(microGesetureParallelTechnique);
                    break;

                case multiselectionTechnique.microTapHoldParallel:
                    EnableTechnique(microTapHoldParallelTechnique);
                    break;

                case multiselectionTechnique.pinchParallel:
                    EnableTechnique(semiPinchParallelTechnique);
                    break;

                case multiselectionTechnique.middlePinchParallel:
                    EnableTechnique(middlePinchParallelTechnique);
                    break;
                    
                default:
                    throw new NotImplementedException();
            }
        }
    }

    private void DisableAllTechniques()
    {
        semiSwipeTechnique.Active = false;
        semiTiltTechnique.Active = false;
        semiNDHTechnique.Active = false;
        semiDwellTechnique.Active = false;
        semiSwipeParallelTechnique.Active = false;
        microGesetureParallelTechnique.Active = false;
        microTapHoldParallelTechnique.Active = false;
        semiPinchParallelTechnique.Active = false;
        middlePinchParallelTechnique.Active = false;

        subGestureIndicator.disableCursor();
    }

    public MOSTechniqueBase CurrentTechniqueScript { get; private set; } = null;

    private void EnableTechnique(MOSTechniqueBase technique)
    {
        DisableAllTechniques();
        technique.Active = true;
        CurrentTechniqueScript = technique;

        if (technique is MOS_semiSwipe)
        {
            //gazeCursor.useGazeCursor = false;
        }
        else if (technique is MOS_semiTilt)
        {
            //gazeCursor.useGazeCursor = false;
        }
        else if (technique is MOS_semiDwell)
        {
            //gazeCursor.useGazeCursor = false;
        }
        else if (technique is MOS_semiNDH)
        {
            //gazeCursor.useGazeCursor = false;
        }
        else if (technique is MOS_semiSwipeParallel)
        {
            //gazeCursor.useGazeCursor = false;
        }
        else if (technique is MOS_microGestureParallel)
        {
            //gazeCursor.useGazeCursor = false;
        }
        else if (technique is MOS_microTapHoldParallel)
        {
            subGestureIndicator.setSubGesture("Microgesture");
            //gazeCursor.useGazeCursor = false;
        }
        else if (technique is MOS_semiPinchParallel)
        {
            //gazeCursor.useGazeCursor = false;
        }
        else if (technique is MOS_middlePinchParallel)
        {
            subGestureIndicator.setSubGesture("Middle");
            subGestureIndicator.enableCursor();
            //gazeCursor.useGazeCursor = false;
        }
    }


    // Start is called before the first frame update
    void Start()
    {
        CurrentTechnique = startupTechnique;
    }

    // Update is called once per frame
    void Update()
    {
        bool techniqueChanged = true;
        
        /*
        if (Input.GetKeyDown(KeyCode.N))
        {
            CurrentTechnique = multiselectionTechnique.None;
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            CurrentTechnique = multiselectionTechnique.semiSwipe;
        }
        else if (Input.GetKeyDown(KeyCode.P))
        {
            CurrentTechnique = multiselectionTechnique.semiSwipeParallel;
        }
        else if (Input.GetKeyDown(KeyCode.M))
        {
            CurrentTechnique = multiselectionTechnique.microParallel;
        }
        else if (Input.GetKeyDown(KeyCode.H))
        {
            CurrentTechnique = multiselectionTechnique.microTapHoldParallel;
        }
        else if (Input.GetKeyDown(KeyCode.L))
        {
            CurrentTechnique = multiselectionTechnique.pinchParallel;
        }
        else if (Input.GetKeyDown(KeyCode.C))
        {
            CurrentTechnique = multiselectionTechnique.middlePinchParallel;
        }
        else
        {
            techniqueChanged = false;
        }
        */
        techniqueChanged = false;

        if (techniqueChanged){
            Debug.Log("MOS Technique Changed! Current Multiselection technique is based on : " + CurrentTechnique);
        }
    }
}
