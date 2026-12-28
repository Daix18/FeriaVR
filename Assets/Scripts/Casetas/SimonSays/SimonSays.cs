using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class SimonSays : MonoBehaviour
{
    [Header("Durations")]
    [SerializeField] private float lightDuration;
    [SerializeField] private float pauseDuration;
    [SerializeField] private int numberOfBlinks;

    [Header("Texts")]
    [SerializeField] private TMP_Text roundText;
    [SerializeField] private TMP_Text recordText;
    [SerializeField] private TMP_Text modeText;

    [Header("Haptics")]
    [SerializeField] private bool twoHandsMode;
    [SerializeField] private HapticImpulsePlayer leftHaptics;
    [SerializeField] private HapticImpulsePlayer rightHaptics;


    [Header("Lights")]
    [SerializeField] private List<SimonSaysLight> lights;


    //Private Variables
    List<int> PlaySequence = new List<int>();

    enum State { Waiting, Showing, Repeating, End}

    State state = State.Waiting;

    AudioSource errorSound;

    int PlayerIndex;

    int record;

    //Bools for Triggers and Grips
    bool pressedLeftTrigger;
    bool pressedRightTrigger;
    bool pressedLeftGrip;
    bool pressedRightGrip;

    private void Update()
    {
        CheckButton(InputReaderManager.instance.LeftButtonA, 1, leftHaptics);
        CheckButton(InputReaderManager.instance.LeftButtonB, 0, leftHaptics);
        CheckButton(InputReaderManager.instance.RightButtonA, 3, rightHaptics);
        CheckButton(InputReaderManager.instance.RightButtonB, 2,rightHaptics);
        CheckTrigger(InputReaderManager.instance.LeftTrigger, ref pressedLeftTrigger, 4, leftHaptics);
        CheckTrigger(InputReaderManager.instance.RightGrip, ref pressedRightGrip, 5, rightHaptics);

        if (!twoHandsMode)
        {
           CheckTrigger(InputReaderManager.instance.RightTrigger, ref pressedRightTrigger, 4, rightHaptics);
           CheckTrigger(InputReaderManager.instance.LeftGrip, ref pressedLeftGrip, 5, leftHaptics);
        }
    }

    private void Awake()
    {
        errorSound = GetComponent<AudioSource>();
    }

    async Awaitable Sequence()
    {
        state = State.Showing;
        PlaySequence.Add(Random.Range(0, lights.Count));
        int steps = (PlaySequence.Count - 1) / 3;
        float currentDuration = lightDuration - steps * 0.1f;
        if (currentDuration < 0.2f)
            currentDuration = 0.2f;
        roundText.SetText("Round: " + PlaySequence.Count);
        for (int i = 0; i < PlaySequence.Count ; i++)
        {
            await Awaitable.WaitForSecondsAsync(pauseDuration);
            await lights[PlaySequence[i]].TurnOn(currentDuration);
        }
        state = State.Repeating;
        PlayerIndex = 0;
    }

    async Awaitable PressLight(int index, HapticImpulsePlayer haptics)
    {
        if (state != State.Repeating)
        {
            return;
        }

        if (index == PlaySequence[PlayerIndex])
        {
            PlayerIndex++;
            haptics.SendHapticImpulse(0.5f, 0.1f);
            if (PlayerIndex < PlaySequence.Count)
                lights[index].TurnOn(lightDuration);

            if (PlayerIndex == PlaySequence.Count)
            {
                state = State.Showing;
                await lights[index].TurnOn(lightDuration);
                Sequence();
            }

        }
        else
            EndGame();
    }

    async Awaitable BlinkAll()
    {
        for (int i = 0; i < numberOfBlinks; i++)
        {
            for (int j = 0; j < lights.Count; j++)
            {
                lights[j].TurnOn(0.2f, false);
            }

            rightHaptics.SendHapticImpulse(1.0f, 0.2f);
            leftHaptics.SendHapticImpulse(1.0f, 0.2f);
            await Awaitable.WaitForSecondsAsync(lightDuration);
        }
    }

    void CheckButton(InputActionReference actionReference, int light, HapticImpulsePlayer haptics)
    {
        if (actionReference.action.WasPressedThisFrame())
            PressLight(light, haptics);
    }
    
    void CheckTrigger(InputActionReference actionReference, ref bool isPressed, int light, HapticImpulsePlayer haptics)
    {

        if(actionReference.action.ReadValue<float>() > 0.8f && !isPressed)
        {
            PressLight(light, haptics);
            isPressed = true;
        }
        else if (actionReference.action.ReadValue<float>() < 0.6f)
            isPressed = false;
    }

    public void ToggleMode()
    {
        if (state ==  State.Showing || state == State.Repeating)
            return;
        twoHandsMode = !twoHandsMode;
        modeText.SetText("Two Hands Mode: " +  twoHandsMode);
    }

    public void StartGame()
    {
        if(state == State.Showing)
            return;

        PlaySequence.Clear();
        PlayerIndex = 0;
        Sequence();
    }

    async Awaitable EndGame()
    {
        int wonRounds = PlaySequence.Count - 1;

        if (wonRounds> record)
            record = wonRounds;

        recordText.SetText("Record: " +  record);
        errorSound.Play();
        await BlinkAll();
        leftHaptics.SendHapticImpulse(1.0f, 0.5f);
        rightHaptics.SendHapticImpulse(1.0f, 0.5f);
        state = State.End;
    }
}
