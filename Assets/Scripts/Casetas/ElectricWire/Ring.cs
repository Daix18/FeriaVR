using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using UnityEngine;

public class Ring : MonoBehaviour
{
    [Header("Game Script")]
    [SerializeField] private WireGame wireGame;
    [Header("Colliders")]
    [SerializeField] private Collider[] ringColliders;

    [Header("Haptics")]
    [SerializeField] private HapticImpulsePlayer leftHaptics;
    [SerializeField] private HapticImpulsePlayer rightHaptics;


    private void Update()
    {
        //TO DO: Hacer que funcione en base el estado, que solo funcione cuando estas jugando
        float d = MinDistance();

        if (d < 0.02f)
            rightHaptics.SendHapticImpulse(0.6f * (1 - d / 0.02f), 0.1f);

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


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Wire"))
            wireGame.RegisterTouch();
        if (other.CompareTag("StartPoint"))
            wireGame.StartGame();
        if (other.CompareTag("EndPoint"))
            wireGame.FinishGame();
    }
}
