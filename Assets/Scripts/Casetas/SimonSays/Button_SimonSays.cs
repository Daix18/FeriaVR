using UnityEngine;
using UnityEngine.Events;

public class Button_SimonSays : MonoBehaviour
{
    [SerializeField] private Transform button;

    [SerializeField] private SimonSays simonSays;

    [Header("Event")]
    [SerializeField] private UnityEvent onPressed;

    Vector3 startPoint;

    AudioSource audioSource;

    private void Awake()
    {
        startPoint = button.transform.localPosition;
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hand"))
        {
            button.localPosition = startPoint - Vector3.up * 0.02f;
            audioSource.Play();
            onPressed.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Hand"))
            button.transform.localPosition = startPoint;
    }
}
