using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit
 .Inputs.Haptics;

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

    void Update()
    {
        float gatilloValue = RightTrigger.action.ReadValue<float>();
        //Vector3 sGatillo = GatilloPivot.localScale;
        //sGatillo.y = Mathf.Max(0.1f, gatilloValue);
        //GatilloPivot.localScale = sGatillo;

        float gripValue = RightGrip.action.ReadValue<float>();
        //Vector3 sGrip = GripPivot.localScale;
        //sGrip.y = Mathf.Max(0.1f, gripValue);
        //GripPivot.localScale = sGrip;

        //BotonASphere.GetComponent<MeshRenderer>().material.color = BotonA.action.IsPressed()
        //    ? Color.yellow : Color.black;
        //BotonBSphere.GetComponent<MeshRenderer>().material.color = BotonB.action.IsPressed()
        //    ? Color.green : Color.black;

        //float maxHorizontalScale = Mathf.Max(transform.lossyScale.x, transform.lossyScale.z);
        //float radius = BackJSCyl.GetComponent<CapsuleCollider>().radius * maxHorizontalScale;

        //JoyStickSphere.transform.localPosition = new Vector3(-j.x, 0, j.y) * radius;
    }
}
