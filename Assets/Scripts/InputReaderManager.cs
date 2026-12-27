using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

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

    private void OnEnable()
    { 
        RightTrigger.action.Enable(); RightGrip.action.Enable(); RightButtonA.action.Enable(); 
        RightButtonB.action.Enable(); RightJoystick.action.Enable(); RightJoystickClick.action.Enable();

        LeftTrigger.action.Enable(); LeftGrip.action.Enable(); LeftButtonA.action.Enable();
        LeftButtonB.action.Enable(); LeftJoystick.action.Enable(); LeftJoystickClick.action.Enable();
    }
}
