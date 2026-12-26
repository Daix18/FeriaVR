using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit
 .Inputs.Haptics;

public class InputReaderManager : MonoBehaviour
{
    [Header("GameObjects")]
    [SerializeField] GameObject GatilloBar;
    [SerializeField] Transform GatilloPivot;
    [SerializeField] Transform GripPivot;
    [SerializeField] GameObject GripBar;
    [SerializeField] GameObject BotonASphere;
    [SerializeField] GameObject BotonBSphere;
    [SerializeField] GameObject JoyStickSphere;
    [SerializeField] GameObject BackJSCyl;

    [Header("Input Controller")]
    //Left Controller
    [SerializeField] InputActionReference Gatillo;
    [SerializeField] InputActionReference Grip;
    [SerializeField] InputActionReference BotonA;
    [SerializeField] InputActionReference BotonB;
    [SerializeField] InputActionReference Joystick;
    [SerializeField] InputActionReference JoystickClick;

    [SerializeField] HapticImpulsePlayer mando;

    private void OnEnable()
    { 
        Gatillo.action.Enable(); Grip.action.Enable(); BotonA.action.Enable(); 
        BotonB.action.Enable(); Joystick.action.Enable(); JoystickClick.action.Enable();
    }


    void Update()
    {
        float gatilloValue = Gatillo.action.ReadValue<float>();
        Vector3 sGatillo = GatilloPivot.localScale;
        sGatillo.y = Mathf.Max(0.1f, gatilloValue);
        GatilloPivot.localScale = sGatillo;

        float gripValue = Grip.action.ReadValue<float>();
        Vector3 sGrip = GripPivot.localScale;
        sGrip.y = Mathf.Max(0.1f, gripValue);
        GripPivot.localScale = sGrip;

        BotonASphere.GetComponent<MeshRenderer>().material.color = BotonA.action.IsPressed()
            ? Color.yellow : Color.black;
        BotonBSphere.GetComponent<MeshRenderer>().material.color = BotonB.action.IsPressed()
            ? Color.green : Color.black;

        float maxHorizontalScale = Mathf.Max(transform.lossyScale.x, transform.lossyScale.z);
        float radius = BackJSCyl.GetComponent<CapsuleCollider>().radius * maxHorizontalScale;

        Vector2 j = Joystick.action.ReadValue<Vector2>();
        JoyStickSphere.transform.localPosition = new Vector3(-j.x, 0, j.y) * radius;

        if (gatilloValue > 0.1f)
        {
            mando.SendHapticImpulse(gatilloValue, 0.1f);
        }
    }
}
