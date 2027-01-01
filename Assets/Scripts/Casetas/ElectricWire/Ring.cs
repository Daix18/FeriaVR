using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using UnityEngine;

public class Ring : MonoBehaviour
{
    [Header("Game Script & Settings")]
    [SerializeField] private WireGame wireGame;
    [SerializeField] private float warningDistance;
    [SerializeField] private float maxDistance;

    [Header("Colliders")]
    [SerializeField] private Collider[] ringColliders;

    private void Update()
    {
        if (!wireGame.isPlaying)
            return;
        float d = MinDistance();
        if (maxDistance <= d)
            wireGame.CancelGame();
        if (d < warningDistance && !wireGame.isShocking)
            InputReaderManager.instance.rightHaptics.SendHapticImpulse(0.6f * (1 - d / warningDistance), 0.1f);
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
        {
            if(wireGame.RegisterTouch())
                InputReaderManager.instance.rightHaptics.SendHapticImpulse(1.0f, 0.3f);
        }

        if (other.CompareTag("StartPoint"))
            wireGame.StartGame();
        if (other.CompareTag("EndPoint"))
            wireGame.FinishGame();
    }
}