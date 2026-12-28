using UnityEngine;
using UnityEngine.Events;

public class Button_SimonSays : MonoBehaviour
{
    [SerializeField] private Transform button;

    [SerializeField] private SimonSays simonSays;

    [Header("Event")]
    [SerializeField] private UnityEvent onPressed;

    Vector3 startPoint;

    private void Awake()
    {
        startPoint = button.transform.localPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hand"))
        {
            button.localPosition = startPoint - Vector3.up * 0.02f;
            Debug.Log("Se ha pulsado el boton");
            onPressed.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Hand"))
        {
            button.transform.localPosition = startPoint;
            Debug.Log("Se ha soltado el boton");
        }
    }
}
