using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WireGame : MonoBehaviour
{
    [Header("Variables")]
    [SerializeField] private int numOfLives;
    [SerializeField] private float timeOfPlay;
    [SerializeField] private float shockDuration;
    [SerializeField] private int numberOfBlinks;

    [Header("Texts")]
    [SerializeField] private TMP_Text timeText;

    [Header("Hearts")]
    [SerializeField] private List<Renderer> hearts;     

    public bool isPlaying => state == State.Playing;

    public bool isShocking => timeSinceLastDeath < shockDuration;

    enum State {Waiting, Playing, Finished};

    State state = State.Waiting;

    float timeSinceLastDeath;

    void Update()
    {
        if (state == State.Playing)
        {
            timeSinceLastDeath += Time.deltaTime;
            timeOfPlay += Time.deltaTime;
        }
        timeText.SetText("Time: " +  timeOfPlay.ToString("F1"));
    }

    public void StartGame()
    {
        if (state == State.Playing)
            return;
        else
        {
            numOfLives = 3;
            UpdateHearts();
            timeOfPlay = 0f;
            timeSinceLastDeath = 0f;
            state = State.Playing;
        }
    }

    public void FinishGame()
    {
        if (state == State.Playing)
        {
            state = State.Finished;
            Debug.Log("Tiempo de Juego: " + timeOfPlay);
            Debug.Log("Numero de vidas: " + numOfLives);
        }
    }

    public void CancelGame()
    {
        UpdateHearts();
        numOfLives = 0;
        state = State.Waiting;
    }

    public bool RegisterTouch()
    {
        if (state != State.Playing)
            return false;

        if (timeSinceLastDeath > 1.0f)
        {
            numOfLives--;
            timeSinceLastDeath = 0f;
            BlinkHearts(numOfLives, numOfLives);
            if (numOfLives <= 0)
            {
                BlinkHearts(0, 2);
                numOfLives = 0;
                FinishGame();
            }
            return true;
        }
        return false;
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Count; i++)
        {
            if (i < numOfLives)
                hearts[i].material.SetColor("_EmissionColor", Color.red);
            else
                hearts[i].material.SetColor("_EmissionColor", Color.black);
        }
    }

    async Awaitable BlinkHearts(int first, int last)
    {
        for (int i = 0; i < numberOfBlinks; i++)
        {
            for (int j = first; j <= last; j++)
                hearts[j].material.SetColor("_EmissionColor", Color.red);
            await Awaitable.WaitForSecondsAsync(0.15f);
            for (int k = first; k <= last; k++)
                hearts[k].material.SetColor("_EmissionColor", Color.black);
            await Awaitable.WaitForSecondsAsync(0.15f);
        }
        UpdateHearts();
    }
}
