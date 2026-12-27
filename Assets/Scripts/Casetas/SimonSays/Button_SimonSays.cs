using UnityEngine;

public class Button_SimonSays : MonoBehaviour
{
    [SerializeField] private Transform button;

    [SerializeField] private SimonSays simonSays;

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
            simonSays.StartGame();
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
