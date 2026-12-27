using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SimonSays : MonoBehaviour
{
    [Header("GameObjects")]
    [SerializeField] private List<SimonSaysLight> lights;

    [Header("Durations")]

    [SerializeField] private float lightDuration;
    [SerializeField] private float pauseDuration;

    List<int> PlaySequence = new List<int>();

    enum State { Waiting, Showing, Repeating, End}

    State state = State.Waiting;

    int PlayerIndex;

    private void Update()
    {
        if (InputReaderManager.instance.LeftButtonA.action.WasPressedThisFrame())
            PressLight(1);

        if (InputReaderManager.instance.LeftButtonB.action.WasPressedThisFrame())
            PressLight(0);

        if (InputReaderManager.instance.RightButtonA.action.WasPressedThisFrame())
            PressLight(3);

        if (InputReaderManager.instance.RightButtonB.action.WasPressedThisFrame())
            PressLight(2);
    }


    async Awaitable Sequence()
    {
        state = State.Showing;
        PlaySequence.Add(Random.Range(0, lights.Count));
        for (int i = 0; i < PlaySequence.Count ; i++)
        {
            await Awaitable.WaitForSecondsAsync(pauseDuration);
            await lights[PlaySequence[i]].TurnOn(lightDuration);
        }
        state = State.Repeating;
        PlayerIndex = 0;
    }

    async Awaitable PressLight(int index)
    {
        if (state != State.Repeating)
        {
            return;
        }

        if (index == PlaySequence[PlayerIndex])
        {
            PlayerIndex++;
            if (PlayerIndex < PlaySequence.Count)
                lights[index].TurnOn(lightDuration);
            Debug.Log("Has acertado");

            if (PlayerIndex == PlaySequence.Count)
            {
                Debug.Log("Ronda completada");
                state = State.Showing;
                await lights[index].TurnOn(lightDuration);
                Sequence();
            }
        }
        else
        {
            state = State.End;
            Debug.Log("Has fallado");
        }
    }

    public void StartGame()
    {
        if(state == State.Showing)
            return;

        PlaySequence.Clear();
        PlayerIndex = 0;
        Sequence();
    }
}
