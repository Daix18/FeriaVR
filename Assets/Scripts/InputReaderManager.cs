using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class InputReaderManager : Singleton<InputReaderManager>
{
    [Header("Right Input Controller")]
    public InputActionReference RightTrigger;
    public InputActionReference RightGrip;
    public InputActionReference RightButtonA;
    public InputActionReference RightButtonB;
    [SerializeField] InputActionReference RightJoystick;
    [SerializeField] InputActionReference RightJoystickClick;

    [Header("Left Input Controller")]
    public InputActionReference LeftTrigger;
    public InputActionReference LeftGrip;
    public InputActionReference LeftButtonA;
    public InputActionReference LeftButtonB;
    [SerializeField] InputActionReference LeftJoystick;
    [SerializeField] InputActionReference LeftJoystickClick;

    //TO DO: Hacer que el Input Reader Manager guarde los dos mandos y que se pueda usar desde otros scripts.
    [Header("Haptics")]
    public HapticImpulsePlayer leftHaptics;
    public HapticImpulsePlayer rightHaptics;

    private void OnEnable()
    { 
        RightTrigger.action.Enable(); RightGrip.action.Enable(); RightButtonA.action.Enable(); 
        RightButtonB.action.Enable(); RightJoystick.action.Enable(); RightJoystickClick.action.Enable();

        LeftTrigger.action.Enable(); LeftGrip.action.Enable(); LeftButtonA.action.Enable();
        LeftButtonB.action.Enable(); LeftJoystick.action.Enable(); LeftJoystickClick.action.Enable();
    }

    public HapticImpulsePlayer GetHaptics (InteractorHandedness hand)
    {
        if (hand == InteractorHandedness.Left)
            return leftHaptics;
        return rightHaptics;
    }
}
