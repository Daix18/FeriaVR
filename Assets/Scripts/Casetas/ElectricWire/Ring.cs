using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class Ring : MonoBehaviour
{
    [Header("Game Script & Settings")]
    [SerializeField] private WireGame wireGame;
    [SerializeField] private float warningDistance;
    [SerializeField] private float maxDistance;

    [Header("Particle & Audio")]
    [SerializeField] private ParticleSystem particle;
    [SerializeField] private AudioSource shockSound;

    [Header("Transforms")]
    [SerializeField] private Transform leftGrabPoint;
    [SerializeField] private Transform rightGrabPoint;

    [Header("Colliders")]
    [SerializeField] private Collider[] ringColliders;

    private HapticImpulsePlayer currentHaptics;
    private XRGrabInteractable grabInteractable;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    private void Update()
    {
        if (!wireGame.isPlaying || !grabInteractable.isSelected)
            return;
        float d = MinDistance();
        if (maxDistance <= d)
            wireGame.CancelGame();
        if (d < warningDistance && !wireGame.isShocking)
            currentHaptics.SendHapticImpulse(0.6f * (1 - d / warningDistance), 0.1f);
    }

    float MinDistance()
    {
        float minDistance = Mathf.Infinity;
        Collider[] wireSegments = Physics.OverlapSphere(transform.position, 0.1f, LayerMask.GetMask("Wire"));
        foreach (Collider sides in ringColliders)
        {
            foreach (Collider wire in wireSegments)
            {
                Vector3 pWire = wire.ClosestPoint(sides.GetComponent<Transform>().position);
                Vector3 pSide = sides.ClosestPoint(pWire);
                pWire = wire.ClosestPoint(pSide);
                minDistance = Mathf.Min(minDistance, Vector3.Distance(pSide, pWire));
            }
        }
        return minDistance;
    }

    public void OnGrab (SelectEnterEventArgs args)
    {
        currentHaptics = InputReaderManager.instance.GetHaptics(args.interactorObject.handedness);
        if (args.interactorObject.handedness == InteractorHandedness.Left)
            grabInteractable.attachTransform = leftGrabPoint;
        else
            grabInteractable.attachTransform = rightGrabPoint;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Wire"))
        {
            if(wireGame.RegisterTouch())
            {
                currentHaptics.SendHapticImpulse(1.0f, 0.3f);
                particle.transform.position = other.ClosestPoint(transform.position);
                particle.Play();
                shockSound.Play();
            }
        }

        if (other.CompareTag("StartPoint"))
            wireGame.StartGame();
        if (other.CompareTag("EndPoint"))
            wireGame.FinishGame();
    }
}